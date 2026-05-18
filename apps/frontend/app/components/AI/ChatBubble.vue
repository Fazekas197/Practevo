<script setup lang="ts">
	import type { AgentType } from "~/types/ai";

	interface Props {
		message: string;
		role: "user" | "assistant";
		streaming?: boolean;
		agentType?: AgentType | null;
	}

	withDefaults(defineProps<Props>(), {
		streaming: false,
		agentType: null,
	});
</script>

<template>
	<!-- User message -->
	<UChatMessage
		v-if="role === 'user'"
		id="user-msg"
		role="user"
		side="right"
		variant="soft"
		:parts="[{ type: 'text', text: message }]"
		:ui="{
			content: 'bg-bg-tertiary text-text-secondary rounded-xl',
		}"
	/>

	<!-- Assistant message -->
	<UChatMessage
		v-else
		id="assistant-msg"
		role="assistant"
		side="left"
		variant="naked"
		:parts="[{ type: 'text', text: message }]"
	>
		<template #content>
			<AIExercisePreviewCard 
				v-if="agentType === 'ExerciseGenerator'" 
				:jsonString="message" 
			/>
			<Comark
				v-else
				class="ai-response"
				:markdown="message"
				:streaming="streaming"
			/>
		</template>
	</UChatMessage>
</template>
