<script setup lang="ts">
import { computed, ref, onMounted, nextTick } from "vue";
import { useRoute } from "vue-router";
import { useAiStore } from "~/stores/useAiStore";

const route = useRoute();
const aiStore = useAiStore();

const sessionId = computed(() => Number(route.params.id));
const currentSession = computed(() => aiStore.getSessionById(sessionId.value));

const currentInput = ref("");
const isSending = ref(false);
const chatContainer = ref<HTMLElement | null>(null);

const scrollToBottom = async () => {
	await nextTick();
	if (chatContainer.value) {
		chatContainer.value.scrollTop = chatContainer.value.scrollHeight;
	}
};

onMounted(() => {
	scrollToBottom();
});

const handleSend = async () => {
	if (!currentInput.value.trim() || isSending.value) return;

	const messageText = currentInput.value;
	currentInput.value = "";
	isSending.value = true;

	// Optimistic UI update (optional, but good for UX)
	if (currentSession.value) {
		currentSession.value.messages.push({
			id: -Date.now(),
			message: messageText,
			role: "user",
			agentType: null,
			createdAt: new Date().toISOString(),
		});
		scrollToBottom();
	}

	try {
		await aiStore.sendMessage({
			sessionId: sessionId.value,
			message: messageText,
			agentType: null,
		});
		// Since the backend returns the new message in the chat response but doesn't return the full history,
		// and we don't have socket updates yet, we should re-fetch the session to get the latest messages
		await aiStore.fetchSessions();
		scrollToBottom();
	} finally {
		isSending.value = false;
	}
};
</script>

<template>
	<div class="flex-1 flex flex-col h-full overflow-hidden">
		<div
			ref="chatContainer"
			class="flex-1 overflow-y-auto space-y-4 py-4 scroll-smooth"
		>
			<template v-if="currentSession">
				<AIChatBubble
					v-for="msg in currentSession.messages"
					:key="msg.id"
					:message="msg.message"
					:role="msg.role"
				/>
			</template>
			<div
				v-else-if="aiStore.loading"
				class="flex justify-center items-center h-full"
			>
				<UIcon name="i-lucide-loader-2" class="w-8 h-8 animate-spin text-primary" />
			</div>
			<div v-else class="flex justify-center items-center h-full text-text-grey">
				Session not found.
			</div>
		</div>

		<div class="shrink-0 py-4">
			<UChatPrompt
				v-model="currentInput"
				@submit="handleSend"
				variant="soft"
				:maxrows="4"
				autoresize
				:ui="{
					root: 'bg-bg-secondary',
					body: 'items-center bg-bg-secondary',
				}"
			>
				<UChatPromptSubmit
					:loading="isSending"
					class="rounded-full p-2 lg:p-2 w-fit!"
				/>
			</UChatPrompt>
		</div>
	</div>
</template>
