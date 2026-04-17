<script setup lang="ts">
	const props = withDefaults(
		defineProps<{
			avatar?: string;
			name?: string;
			description?: string;
			link?: string;
		}>(),
		{
			avatar: "/avatars/prof-cadence.png",
			name: "Prof Cadence",
			description:
				"Your Socratic guide to deep musical understanding. I blend conservatory rigor with simple analogies...",
			link: "/",
		},
	);
</script>

<template>
	<div
		class="w-fit lg:max-w-xs space-y-6 lg:space-y-8 p-4 lg:p-6 rounded-2xl bg-bg-secondary"
	>
		<!-- TOP SECTION -->
		<div class="flex items-center gap-x-3 lg:gap-x-4">
			<UAvatar :alt="name" size="lg" />
			<h3>{{ name }}</h3>
		</div>

		<!-- MID SECTION -->
		<p class="text-text-grey">{{ description }}</p>

		<!-- BOTTOM SECTION -->
		<UButton :to="link" trailing-icon="i-lucide-arrow-right"
			>Start Chat</UButton
		>
	</div>
</template>
