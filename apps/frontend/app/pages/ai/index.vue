<script setup lang="ts">
	definePageMeta({
		layout: "ai",
	});

	useSeoMeta({
		title: 'AI Assistant | Practevo',
		description: 'Get personalized music coaching, theory explanations, and practice exercises from your AI assistant.',
		robots: 'noindex, nofollow',
		ogTitle: 'AI Assistant | Practevo',
		ogDescription: 'Get personalized music coaching, theory explanations, and practice exercises from your AI assistant.',
		ogType: 'website',
		ogSiteName: 'Practevo',
		twitterCard: 'summary',
	});
</script>

<template>
	<AIChatLayout>
		<div class="h-full flex items-center justify-center">
			<div class="text-center space-y-4 max-w-lg mx-auto px-4">
				<div
					class="w-16 h-16 bg-primary/20 text-primary rounded-full flex items-center justify-center mx-auto"
				>
					<UIcon name="i-lucide-sparkles" class="w-8 h-8" />
				</div>
				<h2 class="text-2xl font-semibold text-text">
					How can I help you?
				</h2>
				<p class="text-text-grey text-sm">
					Start a new conversation about music theory, rhythm,
					technique, or ask for a new practice exercise.
				</p>
			</div>
		</div>
	</AIChatLayout>
</template>
