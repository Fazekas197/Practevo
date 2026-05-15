<script setup lang="ts">
	interface Props {
		message: string;
		role: "user" | "assistant";
		streaming?: boolean;
	}

	withDefaults(defineProps<Props>(), {
		streaming: false,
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
			<div class="prose text-white">
				<Comark :markdown="message" :streaming="streaming" />
			</div>
		</template>
	</UChatMessage>
</template>
