<script setup lang="ts">
	import { motion } from "motion-v";

	definePageMeta({
		layout: "ai",
	});

	const route = useRoute();
	const aiStore = useAiStore();

	const chatContainer = ref<HTMLElement | null>(null);

	const sessionId = computed(() => Number(route.params.id));
	const currentSession = computed(() =>
		aiStore.getSessionById(sessionId.value),
	);

	const chatStatus = computed(() => {
		if (aiStore.sending) return "submitted";
		return "ready";
	});

	// Scroll to bottom whenever messages change
	watch(
		() => currentSession.value?.messages.length,
		async () => {
			await nextTick();
			if (chatContainer.value) {
				chatContainer.value.scrollTop =
					chatContainer.value.scrollHeight;
			}
		},
		{ immediate: true },
	);

	useSeoMeta({
		title: "AI Chat | Practevo",
		description:
			"Continue your conversation with the Practevo AI music coach.",
		robots: "noindex, nofollow",
		ogTitle: "AI Chat | Practevo",
		ogDescription:
			"Continue your conversation with the Practevo AI music coach.",
		ogType: "website",
		ogSiteName: "Practevo",
		twitterCard: "summary",
	});
</script>

<template>
	<AIChatLayout>
		<motion.div
			class="flex flex-col h-full w-full overflow-hidden"
			:initial="{ opacity: 0 }"
			:animate="{ opacity: 1 }"
			:transition="{ duration: 0.3 }"
		>
			<div
				ref="chatContainer"
				class="flex-1 overflow-y-auto space-y-4 py-4 px-4 w-full max-w-4xl mx-auto scroll-smooth"
			>
				<template v-if="currentSession?.messages.length">
					<UChatMessages
						:status="chatStatus"
						:auto-scroll="false"
						class="space-y-5"
					>
						<AIChatBubble
							v-for="msg in currentSession.messages"
							:key="msg.id"
							:message="msg.message"
							:role="msg.role"
							:agentType="msg.agentType"
							:streaming="aiStore.sending && msg.id < 0"
						/>
					</UChatMessages>
				</template>
				<!-- Session was just created, waiting for first message -->
				<div
					v-else-if="
						currentSession && !currentSession.messages.length
					"
					class="flex justify-center items-center h-full text-text-grey"
				>
					<div class="text-center space-y-2">
						<UIcon
							name="i-lucide-sparkles"
							class="w-8 h-8 text-primary mx-auto"
						/>
						<p class="text-sm">Type your message below to start</p>
					</div>
				</div>

				<!-- Initial loading -->
				<div
					v-else-if="aiStore.loading"
					class="flex justify-center items-center h-full"
				>
					<UIcon
						name="i-lucide-loader-2"
						class="w-8 h-8 animate-spin text-primary"
					/>
				</div>

				<!-- Session truly not found -->
				<div
					v-else
					class="flex justify-center items-center h-full text-text-grey"
				>
					Session not found.
				</div>
			</div>
		</motion.div>
	</AIChatLayout>
</template>
