<script setup lang="ts">
import { computed, ref, onMounted, nextTick, watch } from "vue";
import { useRoute } from "vue-router";
import { useAiStore } from "~/stores/useAiStore";

const route = useRoute();
const aiStore = useAiStore();

const sessionId = computed(() => Number(route.params.id));
const currentSession = computed(() =>
	aiStore.getSessionById(sessionId.value),
);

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

// Auto scroll to bottom when new messages are added
watch(
	() => currentSession.value?.messages.length,
	() => {
		scrollToBottom();
	},
);
</script>

<template>
	<div class="flex-1 flex flex-col h-full overflow-hidden items-center">
		<div
			ref="chatContainer"
			class="flex-1 overflow-y-auto space-y-4 py-4 px-4 w-full max-w-4xl mx-auto scroll-smooth"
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
				<UIcon
					name="i-lucide-loader-2"
					class="w-8 h-8 animate-spin text-primary"
				/>
			</div>
			<div
				v-else
				class="flex justify-center items-center h-full text-text-grey"
			>
				Session not found.
			</div>
		</div>
	</div>
</template>
