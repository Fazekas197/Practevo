<script setup lang="ts">
	const route = useRoute();
	const router = useRouter();
	const aiStore = useAiStore();

	const currentInput = ref("");

	const sessionId = computed(() => {
		return route.params.id ? Number(route.params.id) : null;
	});

	const isQuotaExhausted = computed(() => {
		return (
			!!aiStore.quota &&
			(aiStore.quota.messagesRemaining <= 0 ||
				aiStore.quota.tokensRemaining <= 0)
		);
	});

	const resetTime = computed(() => {
		if (!aiStore.quota?.windowResetUtc) return "";
		return new Date(aiStore.quota.windowResetUtc).toLocaleTimeString([], {
			hour: "2-digit",
			minute: "2-digit",
		});
	});

	onMounted(() => {
		aiStore.fetchQuota();
	});

	const handleSend = async () => {
		if (
			!currentInput.value.trim() ||
			aiStore.sending ||
			isQuotaExhausted.value
		)
			return;

		const messageText = currentInput.value.trim();
		currentInput.value = "";

		if (!sessionId.value) {
			// New chat: create session eagerly → navigate immediately → then send
			const newSessionId = await aiStore.createSession();
			if (!newSessionId) return;

			await router.push(`/ai/${newSessionId}`);

			// Send the message after navigation — session already exists in store
			await aiStore.sendMessage(newSessionId, messageText);
		} else {
			// Existing session: optimistic update handles the UI instantly
			await aiStore.sendMessage(sessionId.value, messageText);
		}
	};
</script>

<template>
	<div
		class="lg:pr-76 xl:pr-84 2xl:pr-96 flex flex-col h-[calc(100dvh-11.5rem)] lg:h-[calc(100dvh-6rem)]"
	>
		<div
			class="space-y-7 lg:space-y-10 flex items-baseline justify-between shrink-0"
		>
			<PageHeader title="AI Assistant" description="" />

			<USlideover
				side="right"
				class="lg:hidden"
				:overlay="false"
				title="Recent Discussions"
				:ui="{ title: 'text-white', header: 'px-8!' }"
			>
				<UButton
					icon="i-lucide-history"
					variant="ghost"
					size="xl"
					class="w-fit rounded-xl text-white"
				/>
				<template #body>
					<AIHistorySidebar />
				</template>
			</USlideover>
		</div>

		<!-- Child content will render here -->
		<div class="flex-1 overflow-hidden">
			<slot />
		</div>

		<!-- Shared UChatPrompt at the bottom of all AI views -->
		<div class="shrink-0 px-4 w-full max-w-4xl mx-auto space-y-3">
			<div
				v-if="isQuotaExhausted"
				class="flex items-center justify-center gap-2 p-3 bg-bg-secondary border border-white/5 rounded-xl text-sm text-text-grey animate-in fade-in slide-in-from-bottom-2"
			>
				<UIcon name="i-lucide-clock" class="w-4 h-4" />
				<span>You are out of free messages until {{ resetTime }}</span>
			</div>

			<UChatPrompt
				v-model="currentInput"
				@submit="handleSend"
				variant="soft"
				:maxrows="4"
				autoresize
				:disabled="isQuotaExhausted"
				:placeholder="
					isQuotaExhausted
						? 'Message limit reached'
						: 'Ask anything...'
				"
				:ui="{
					root: 'bg-bg-secondary',
					body: 'items-center bg-bg-secondary',
				}"
			>
				<UChatPromptSubmit
					:loading="aiStore.sending"
					:disabled="isQuotaExhausted"
					class="rounded-full p-2 lg:p-2 w-fit!"
				/>
			</UChatPrompt>

			<p class="text-center text-xs text-text-grey">
				This is an AI assistant and can make mistakes. Please
				double-check responses.
			</p>
		</div>

		<!-- Desktop-only: fixed History sidebar -->
		<aside
			class="hidden lg:flex flex-col px-6 py-4 shrink-0 bg-bg-black fixed right-0 top-0 h-dvh z-10"
		>
			<AIHistorySidebar />
		</aside>
	</div>
</template>
