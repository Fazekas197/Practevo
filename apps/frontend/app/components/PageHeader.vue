<script setup lang="ts">
	interface Props {
		title?: string;
		description?: string;
	}

	const props = withDefaults(defineProps<Props>(), {
		title: "Good morning, Alex 👋",
		description:
			"Ready to hit your flow state? You've got 3 active plans today.",
	});
</script>

<template>
	<div class="space-y-1 lg:space-y-3">
		<h1>{{ title }}</h1>
		<h3 v-if="description" class="font-normal text-text-grey">
			{{ description }}
		</h3>
	</div>
</template>
