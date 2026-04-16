<script setup lang="ts">
	const props = withDefaults(
		defineProps<{
			icon?: string;
			title?: string;
			dateRange?: string;
			goalsCompleted?: number;
			goalsTotal?: number;
			journalsCount?: number;
			link?: string;
		}>(),
		{
			icon: "i-lucide-music",
			title: "Guitar Plan",
			dateRange: "12.03.2026 - 12.07.2026",
			goalsCompleted: 0,
			goalsTotal: 10,
			journalsCount: 0,
			link: "/",
		},
	);
</script>

<template>
	<div
		class="w-fit space-y-6 lg:space-y-8 p-4 lg:p-6 rounded-2xl bg-bg-secondary"
	>
		<!-- TOP SECTION -->
		<div class="flex items-center gap-x-3 lg:gap-x-5">
			<div
				class="flex justify-center items-center p-3 lg:p-4 bg-bg-tertiary w-fit rounded-lg text-center"
			>
				<UIcon :name="icon" class="text-secondary size-6 lg:size-7" />
			</div>
			<div>
				<h3>{{ title }}</h3>
				<p class="text-text-grey">{{ dateRange }}</p>
			</div>
		</div>

		<!-- MID SECTION -->
		<div class="flex gap-x-3">
			<div class="p-4 bg-bg space-y-1 flex-1 rounded-md">
				<p
					class="font-extrabold lg:font-bold text-xs lg:text-sm text-text-grey"
				>
					GOALS
				</p>
				<p class="text-lg lg:text-2xl">
					{{ goalsCompleted }}
					<span class="text-text-grey text-base lg:text-lg"
						>/ {{ goalsTotal }}</span
					>
				</p>
			</div>
			<div class="p-4 bg-bg space-y-1 flex-1 rounded-md">
				<p
					class="font-extrabold lg:font-bold text-xs lg:text-sm text-text-grey"
				>
					JOURNALS
				</p>
				<p class="text-lg lg:text-2xl">{{ journalsCount }}</p>
			</div>
		</div>

		<!-- BOTTOM SECTION -->
		<UButton :to="link" trailing-icon="i-lucide-arrow-right"
			>Open Plan</UButton
		>
	</div>
</template>
