<script setup lang="ts">
	import { motion } from "motion-v";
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
	<motion.div
		v-if="role === 'user'"
		:initial="{ opacity: 0, x: 20 }"
		:animate="{ opacity: 1, x: 0 }"
		:transition="{ duration: 0.25 }"
	>
		<UChatMessage
			id="user-msg"
			role="user"
			side="right"
			variant="soft"
			:parts="[{ type: 'text', text: message }]"
			:ui="{
				content: 'bg-bg-tertiary text-text-secondary rounded-xl',
			}"
		/>
	</motion.div>

	<!-- Assistant message -->
	<motion.div
		v-else
		:initial="{ opacity: 0, x: -20 }"
		:animate="{ opacity: 1, x: 0 }"
		:transition="{ duration: 0.3 }"
	>
		<UChatMessage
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
	</motion.div>
</template>
