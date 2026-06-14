<script setup lang="ts">
	import { motion } from "motion-v";

	interface Props {
		title?: string;
		description?: string;
	}

	const props = withDefaults(defineProps<Props>(), {
		title: "Good morning, Alex 👋",
		description: "Ready to hit your flow state?",
	});
</script>

<template>
	<motion.div
		class="space-y-1 lg:space-y-3"
		:initial="{ opacity: 0, y: -10 }"
		:animate="{ opacity: 1, y: 0 }"
		:transition="{ duration: 0.35 }"
	>
		<h1>{{ title }}</h1>
		<h3 v-if="description" class="font-normal text-text-grey">
			{{ description }}
		</h3>
	</motion.div>
</template>
