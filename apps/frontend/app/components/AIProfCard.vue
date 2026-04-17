<script setup lang="ts">
	const props = withDefaults(
		defineProps<{
			name?: string;
			description?: string;
			link?: string;
		}>(),
		{
			name: "Prof Cadence",
			description:
				"Your Socratic guide to deep musical understanding. I blend conservatory rigor with simple analogies...",
			link: "/",
		},
	);
</script>

<template>
	<div
		class="w-full lg:max-w-xs flex flex-col p-4 lg:p-6 rounded-2xl bg-bg-secondary"
	>
		<div class="flex-1 space-y-4 lg:space-y-6 mb-6">
			<!-- TOP SECTION -->
			<div class="flex items-center gap-x-3 lg:gap-x-4">
				<UAvatar :alt="name" size="lg" class="bg-bg-tertiary" />
				<h3>Prof. {{ name }}</h3>
			</div>

			<!-- MID SECTION -->
			<p class="text-text-grey">{{ description }}</p>
		</div>

		<!-- BOTTOM SECTION -->
		<div class="mt-auto">
			<UButton
				:to="link"
				trailing-icon="i-lucide-arrow-right"
				size="lg"
				class="w-full font-semibold justify-center py-2.5 rounded-xl"
				>Start Chat</UButton
			>
		</div>
	</div>
</template>
