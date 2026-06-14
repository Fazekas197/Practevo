<script setup lang="ts">
	import { motion } from "motion-v";
	const props = withDefaults(
		defineProps<{
			icon?: string;
			title?: string;
			dateRange?: string;
			goalsCompleted?: number;
			goalsTotal?: number;
			journalsCount?: number;
			to: string | object;
			isCompleted?: boolean;
			completationDate?: string;
		}>(),
		{
			icon: "i-lucide-music",
			title: "Guitar Plan",
			dateRange: "12.03.2026 - 12.07.2026",
			goalsCompleted: 0,
			goalsTotal: 10,
			journalsCount: 0,
			isCompleted: false,
			completationDate: "Mar 15",
		},
	);
</script>

<template>
	<motion.div
		class="w-fit space-y-6 lg:space-y-8 p-4 lg:p-6 rounded-2xl bg-bg-secondary"
		:class="{ 'bg-bg-tertiary/20': isCompleted }"
		:whileHover="{ scale: 1.02, y: -2 }"
		:whileTap="{ scale: 0.98 }"
		:transition="{ duration: 0.2 }"
	>
		<!-- TOP SECTION -->
		<div class="flex items-center gap-x-3 lg:gap-x-5">
			<div
				class="flex justify-center items-center p-3 lg:p-4 bg-bg-tertiary w-fit rounded-lg text-center"
			>
				<UIcon
					:name="icon"
					class="text-secondary size-6 lg:size-7"
					:class="{ 'text-text-grey': isCompleted }"
				/>
			</div>
			<div>
				<h3 :class="{ 'text-text-grey': isCompleted }">
					{{ title }} Plan
				</h3>
				<p class="text-text-grey" v-if="!isCompleted">
					{{ dateRange }}
				</p>
				<div class="text-text-grey flex items-center gap-x-1" v-else>
					<UIcon
						class="text-green-500"
						name="i-lucide:circle-check"
					/>
					<p>Completed {{ formatDate(completationDate) }}</p>
				</div>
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
		<UButton
			v-if="!isCompleted"
			:to="to"
			trailing-icon="i-lucide-arrow-right"
			>Open Plan</UButton
		>
		<UButton v-else :to="to" variant="soft" trailing-icon="i-lucide-history"
			>Review Plan</UButton
		>
	</motion.div>
</template>
