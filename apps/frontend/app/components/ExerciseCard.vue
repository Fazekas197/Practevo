<script setup lang="ts">
	const props = withDefaults(
		defineProps<{
			type?: string;
			title?: string;
			description?: string;
			id?: number;
		}>(),
		{
			type: "Rhythm",
			title: "Chromatic Speed Burst",
			description:
				"Short, high-intensity finger movement drills for muscle memory development.",
			id: 1,
		},
	);
</script>

<template>
	<div
		class="w-full lg:max-w-xs flex flex-col p-4 lg:p-6 pb-0! rounded-2xl bg-bg-secondary"
	>
		<div class="space-y-3 mb-5 lg:mb-6">
			<Label :type="type" />
			<h3>{{ title }}</h3>
			<p class="text-text-grey">
				{{
					description.length > 100
						? description.slice(0, 100) + "..."
						: description
				}}
			</p>
		</div>

		<div class="mt-auto">
			<UButton
				:to="`/exercises/${id}`"
				variant="link"
				class="px-0 text-text-grey hover:text-text transition-colors"
				>VIEW DETAILS</UButton
			>
		</div>
	</div>
</template>
