<script setup lang="ts">
	import { motion } from "motion-v";
	const props = withDefaults(
		defineProps<{
			type?: string;
			title?: string;
			duration?: number;
			bpm?: number;
			description?: string;
			notes?: string;
			to?: string | object | null;
			readonly?: boolean;
		}>(),
		{
			type: "Theory",
			title: "Circle of Fifths Arpeggios",
			duration: 10,
			bpm: 112,
			description:
				"This advanced harmonic mapping exercise focuses on internalizing the voice-leading relationships between dominant and major tonalities. By navigating the circle of fifths using structured arpeggio patterns, we develop a physiological map of the instrument that transcends individual keys. The primary purpose is to eliminate technical hesitation when transitioning through complex modulations, ensuring that the muscular response is as fluid as the conceptual understanding of the harmony.",
			notes: '"Focus on the transition between G7 and Cmaj7. Thumb position felt a bit stiff in the third octave."',
		},
	);
</script>

<template>
	<motion.div
		class="w-full space-y-4 p-4 lg:p-6 rounded-2xl bg-bg-secondary"
		:whileHover="{ scale: 1.01 }"
		:transition="{ duration: 0.2 }"
	>
		<!-- TOP SECTION -->
		<div class="space-y-2">
			<div class="flex justify-between">
				<NuxtLink v-if="to" :to="to">
					<div class="flex items-center gap-x-2">
						<h3>{{ title }}</h3>
						<UIcon
							name="i-lucide-arrow-right"
							class="size-4 my-auto"
						/>
					</div>
				</NuxtLink>
				<div v-else>
					<div class="flex items-center gap-x-2">
						<h3>{{ title }}</h3>
					</div>
				</div>
				<div v-if="!readonly" class="flex items-center gap-1">
					<UButton
						variant="ghost"
						icon="i-lucide-pencil"
						class="text-text-grey hover:text-secondary"
						@click="$emit('edit')"
					/>
					<UButton
						variant="ghost"
						icon="i-lucide-trash-2"
						class="text-text-grey hover:text-red-400"
						@click="$emit('remove')"
					/>
				</div>
			</div>
			<div class="flex items-center gap-x-2 text-text-grey">
				<Label :type="type" />
				<span class="text-xs lg:text-sm">•</span>
				<div class="flex items-center gap-x-1">
					<UIcon
						name="i-lucide-clock"
						class="size-3.5 text-secondary"
					/>
					<span class="text-xs lg:text-sm text-text"
						>{{ duration }} min</span
					>
				</div>
				<span class="text-xs lg:text-sm">•</span>
				<div class="flex items-center gap-x-1">
					<UIcon
						name="i-lucide-gauge"
						class="size-3.5 text-secondary"
					/>
					<span class="text-xs lg:text-sm text-text"
						>{{ bpm }} BPM</span
					>
				</div>
			</div>
		</div>

		<!-- MID SECTION -->
		<p class="text-text-secondary">
			{{
				description.length > 300
					? description.slice(0, 300) + "..."
					: description
			}}
		</p>

		<!-- BOTTOM SECTION -->
		<div v-if="notes" class="p-4 bg-bg rounded-lg space-y-2">
			<p
				class="font-extrabold lg:font-bold text-xs lg:text-sm text-text-grey uppercase tracking-wider"
			>
				Your Notes
			</p>
			<p class="italic text-text-secondary">
				{{ notes }}
			</p>
		</div>
	</motion.div>
</template>
