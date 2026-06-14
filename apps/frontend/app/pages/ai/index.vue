<script setup lang="ts">
	import { motion } from "motion-v";

	definePageMeta({
		layout: "ai",
	});

	useSeoMeta({
		title: "AI Assistant | Practevo",
		description:
			"Get personalized music coaching, theory explanations, and practice exercises from your AI assistant.",
		robots: "noindex, nofollow",
		ogTitle: "AI Assistant | Practevo",
		ogDescription:
			"Get personalized music coaching, theory explanations, and practice exercises from your AI assistant.",
		ogType: "website",
		ogSiteName: "Practevo",
		twitterCard: "summary",
	});
</script>

<template>
	<AIChatLayout>
		<div class="h-full flex items-center justify-center">
			<motion.div
				class="text-center space-y-4 max-w-lg mx-auto px-4"
				:initial="{ opacity: 0, scale: 0.95, y: 15 }"
				:animate="{ opacity: 1, scale: 1, y: 0 }"
				:transition="{ duration: 0.5, ease: 'easeOut' }"
			>
				<motion.div
					class="w-16 h-16 bg-primary/20 text-primary rounded-full flex items-center justify-center mx-auto"
					:animate="{ scale: [1, 1.05, 1] }"
					:transition="{
						repeat: Infinity,
						duration: 2.5,
						ease: 'easeInOut',
					}"
				>
					<UIcon name="i-lucide-sparkles" class="w-8 h-8" />
				</motion.div>
				<h2 class="text-2xl font-semibold text-text">
					How can I help you?
				</h2>
				<p class="text-text-grey text-sm">
					Start a new conversation about music theory, rhythm,
					technique, or ask for a new practice exercise.
				</p>
			</motion.div>
		</div>
	</AIChatLayout>
</template>
