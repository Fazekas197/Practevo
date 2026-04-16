<script setup lang="ts">
	const props = withDefaults(
		defineProps<{
			type?: string;
			title?: string;
			description?: string;
			link?: string;
		}>(),
		{
			type: "Rhythm",
			title: "Chromatic Speed Burst",
			description:
				"Short, high-intensity finger movement drills for muscle memory development.",
			link: "/",
		},
	);
</script>

<template>
	<div
		class="w-full lg:max-w-xs space-y-3 p-4 lg:p-6 rounded-2xl bg-bg-secondary"
	>
		<Label :type="type" />
		<h3>{{ title }}</h3>
		<p class="text-text-grey">
			{{ description }}
		</p>
		<UButton :to="link" variant="link">VIEW DETAILS</UButton>
	</div>
</template>
