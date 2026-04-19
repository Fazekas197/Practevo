<script setup lang="ts">
	const journalInfo = {
		planTitle: "Guitar Plan",
		date: "October 24, 2026",
		concept: "Core Concepts",
		totalDuration: "45m",
	};

	const exercises = [{ id: 1 }, { id: 2 }];
</script>

<template>
	<div class="space-y-7 lg:space-y-10">
		<!-- Header Section -->
		<div class="space-y-4 lg:space-y-5">
			<p
				class="font-extrabold lg:font-bold text-secondary uppercase tracking-[0.15em]"
			>
				Current Plan: {{ journalInfo.planTitle }}
			</p>
			<h1 class="text-text">{{ journalInfo.date }}</h1>

			<div class="flex items-center gap-2 lg:gap-3">
				<Label :type="journalInfo.concept" />

				<div class="flex items-center gap-1 text-text-grey">
					<UIcon name="i-lucide-clock" class="size-4.5 shrink-0" />
					<p class="text-text-grey">
						Total Duration: {{ journalInfo.totalDuration }}
					</p>
				</div>
			</div>
		</div>

		<!-- Exercises Section -->
		<div class="space-y-5 lg:space-y-6">
			<div
				class="flex items-center justify-between gap-5 lg:justify-start"
			>
				<h2>Your Exercises</h2>
				<UButton
					icon="i-lucide-plus"
					label="New Entry"
					class="w-fit rounded-xl px-8! py-2! font-semibold"
				/>
			</div>

			<div class="space-y-4 lg:space-y-6 max-w-4xl">
				<ExerciseJournalCard
					v-for="(exercise, index) in exercises"
					:key="index"
					v-bind="exercise"
					:to="getExerciseRoute(exercise.id)"
				/>
			</div>
		</div>
	</div>
</template>
