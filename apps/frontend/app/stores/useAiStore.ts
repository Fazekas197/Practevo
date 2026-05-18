import { defineStore } from "pinia";
import type { SessionDto, ChatRequest, ChatResponse } from "~/types/ai";

export const useAiStore = defineStore("ai", () => {
	const sessions = ref<SessionDto[]>([]);
	const loading = ref(false);
	const error = ref<string | null>(null);

	const { apiFetch } = useApiFetch();

	const fetchSessions = async () => {
		loading.value = true;
		error.value = null;
		try {
			const data = await apiFetch<SessionDto[]>("/assistant/sessions");
			sessions.value = data;
		} catch (e: any) {
			error.value = e.message || "Failed to fetch chat sessions";
			console.error("fetchSessions error:", e);
		} finally {
			loading.value = false;
		}
	};

	const sendMessage = async (payload: ChatRequest): Promise<ChatResponse | null> => {
		loading.value = true;
		error.value = null;
		try {
			const response = await apiFetch<ChatResponse>("/assistant/chat", {
				method: "POST",
				body: payload,
			});

			return response;
		} catch (e: any) {
			error.value = e.message || "Failed to send message";
			console.error("sendMessage error:", e);
			return null;
		} finally {
			loading.value = false;
		}
	};

	const getSessionById = (id: number) => {
		return sessions.value.find((s) => s.id === id);
	};

	return {
		sessions,
		loading,
		error,
		fetchSessions,
		sendMessage,
		getSessionById,
	};
});
