<script setup lang="ts">
	import { motion } from "motion-v";

	const props = withDefaults(
		defineProps<{
			type?: string;
			title?: string;
			description?: string;
			to?: any;
		}>(),
		{
			type: "Rhythm",
			title: "Chromatic Speed Burst",
			description:
				"Short, high-intensity finger movement drills for muscle memory development.",
			to: "/",
		},
	);
</script>

<template>
	<motion.div
		class="w-full lg:max-w-xs flex flex-col p-4 lg:p-6 pb-0! rounded-2xl bg-bg-secondary"
		:whileHover="{ scale: 1.02, y: -2 }"
		:whileTap="{ scale: 0.98 }"
		:transition="{ duration: 0.2 }"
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
				:to="to"
				variant="link"
				class="px-0 text-text-grey hover:text-text transition-colors"
				>VIEW DETAILS</UButton
			>
		</div>
	</motion.div>
</template>

