<script setup lang="ts">
import { ref } from "vue";
import { useRouter } from "vue-router";
import { useAiStore } from "~/stores/useAiStore";

const aiStore = useAiStore();
const router = useRouter();

const currentInput = ref("");
const isSending = ref(false);

const handleSend = async () => {
	if (!currentInput.value.trim() || isSending.value) return;

	isSending.value = true;
	try {
		const response = await aiStore.sendMessage({
			sessionId: null, // New session
			message: currentInput.value,
			agentType: null, // Let router decide
		});

		if (response?.sessionId) {
			currentInput.value = "";
			router.push(`/ai/${response.sessionId}`);
		}
	} finally {
		isSending.value = false;
	}
};
</script>

<template>
	<div class="flex-1 flex flex-col">
		<div class="flex-1 flex items-center justify-center">
			<div class="text-center space-y-4 max-w-lg mx-auto">
				<div
					class="w-16 h-16 bg-primary/20 text-primary rounded-full flex items-center justify-center mx-auto"
				>
					<UIcon name="i-lucide-sparkles" class="w-8 h-8" />
				</div>
				<h2 class="text-2xl font-semibold text-text">How can I help you?</h2>
				<p class="text-text-grey text-sm">
					Start a new conversation about music theory, rhythm, technique, or ask
					for a new practice exercise.
				</p>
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
