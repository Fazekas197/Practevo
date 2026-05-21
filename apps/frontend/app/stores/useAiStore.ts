import { defineStore } from "pinia";
import type {
	SessionDto,
	ChatResponse,
	CreateSessionResponse,
	AgentType,
	QuotaResponse,
} from "~/types/ai";

export const useAiStore = defineStore("ai", () => {
	const sessions = ref<SessionDto[]>([]);
	const loading = ref(false);
	const sending = ref(false);
	const error = ref<string | null>(null);
	const hasFetched = ref(false);

	const quota = ref<QuotaResponse | null>(null);

	const { apiFetch } = useApiFetch();

	// ── Fetch all sessions (called once on mount) ──────────────────────
	const fetchSessions = async () => {
		loading.value = true;
		error.value = null;
		try {
			sessions.value = await apiFetch<SessionDto[]>(
				"/assistant/sessions",
			);
		} catch (e: any) {
			error.value = e.message || "Failed to fetch chat sessions";
			console.error("fetchSessions error:", e);
		} finally {
			loading.value = false;
			hasFetched.value = true;
		}
	};

	// ── Fetch quota information ───────────────────────────────────────
	const fetchQuota = async () => {
		try {
			quota.value = await apiFetch<QuotaResponse>("/assistant/quota");
		} catch (e: any) {
			console.error("fetchQuota error:", e);
		}
	};

	// ── Create an empty session eagerly (returns ID immediately) ───────
	const createSession = async (): Promise<number | null> => {
		error.value = null;
		try {
			const result = await apiFetch<CreateSessionResponse>(
				"/assistant/sessions",
				{ method: "POST" },
			);

			// Add the empty session to the local store — no re-fetch needed
			sessions.value.unshift({
				id: result.sessionId,
				title: "New conversation",
				createdAt: new Date().toISOString(),
				messages: [],
			});

			return result.sessionId;
		} catch (e: any) {
			error.value = e.message || "Failed to create session";
			console.error("createSession error:", e);
			return null;
		}
	};

	// ── delete session ───────
	const deleteSession = async (id: number) => {
		error.value = null;

		// Optimistic: remove from list immediately
		const backup = sessions.value;
		sessions.value = sessions.value.filter((s) => s.id !== id);

		try {
			await apiFetch(`/assistant/sessions/${id}`, { method: "DELETE" });
		} catch (e: any) {
			// Rollback on failure
			sessions.value = backup;
			error.value = e.message || "Failed to delete session";
			console.error("deleteSession error:", e);
		}
	};

	// ── Send a message with optimistic UI updates ─────────────────────
	const sendMessage = async (
		sessionId: number,
		message: string,
		agentType: AgentType | null = null,
	): Promise<ChatResponse | null> => {
		sending.value = true;
		error.value = null;

		const session = getSessionById(sessionId);

		// Optimistic: append user message immediately with a negative temp ID
		const tempId = -Date.now();
		if (session) {
			session.messages.push({
				id: tempId,
				message,
				role: "user",
				agentType: null,
				createdAt: new Date().toISOString(),
			});

			// Update title if this is the first user message
			if (
				session.messages.filter((m) => m.role === "user").length === 1
			) {
				session.title =
					message.length > 50
						? message.slice(0, 50) + "..."
						: message;
			}
		}

		try {
			const response = await apiFetch<ChatResponse>("/assistant/chat", {
				method: "POST",
				body: { sessionId, message, agentType },
			});

			if (session) {
				// Remove the optimistic temp message
				session.messages = session.messages.filter(
					(m) => m.id !== tempId,
				);

				// Append the real user message + assistant response
				session.messages.push(
					{
						id: Date.now(),
						message,
						role: "user",
						agentType: null,
						createdAt: new Date().toISOString(),
					},
					{
						id: Date.now() + 1,
						message: response.response,
						role: "assistant",
						agentType: response.agentType,
						createdAt: new Date().toISOString(),
					},
				);
			}

			// Clear sending state immediately so the loading dots disappear
			sending.value = false;

			// Update quota in the background — don't block the UI
			fetchQuota();

			return response;
		} catch (e: any) {
			// Rollback: remove the optimistic message
			if (session) {
				session.messages = session.messages.filter(
					(m) => m.id !== tempId,
				);
			}

			if (e.status === 429) {
				// Quota exceeded
				if (e.data?.windowResetUtc) {
					quota.value = {
						messagesRemaining: 0,
						tokensRemaining: 0,
						windowResetUtc: e.data.windowResetUtc,
					};
				}
				error.value = e.data?.message || "Rate limit exceeded";
			} else {
				error.value = e.message || "Failed to send message";
			}

			console.error("sendMessage error:", e);
			return null;
		} finally {
			sending.value = false;
		}
	};

	// ── Lookup helper ─────────────────────────────────────────────────
	const getSessionById = (id: number): SessionDto | undefined => {
		return sessions.value.find((s) => s.id === id);
	};

	return {
		sessions,
		loading,
		sending,
		error,
		quota,
		hasFetched,
		fetchSessions,
		fetchQuota,
		createSession,
		sendMessage,
		getSessionById,
		deleteSession,
	};
});
