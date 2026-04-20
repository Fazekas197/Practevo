<script setup lang="ts">
	const journalInfo = {
		planTitle: "Guitar Plan",
		date: "October 24, 2026",
		concept: "Core Concepts",
		totalDuration: "45m",
	};

	const exercises = [{ id: 1 }, { id: 2 }];

	const exercisesDB = ["Two on Two off", "Fret Finder"];

	const state = reactive({
		exercise: "",
		duration: 0,
		BPM: 0,
		notes: "",
	});

	const onSubmit = (event: any) => {
		console.log("Form submitted", event.data);
	};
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
				<!-- Add Entry Form -->
				<UModal title="Add Exercise in Session" close-icon="i-lucide-x">
					<UButton
						icon="i-lucide-plus"
						label="New Entry"
						class="w-fit rounded-xl px-8! py-2! font-semibold"
					/>

					<template #body>
						<UForm
							:state="state"
							@submit="onSubmit"
							class="space-y-5 lg:space-y-6"
						>
							<UFormField
								name="exercise"
								class="w-full md:flex-2"
								label="Exercise"
							>
								<USelectMenu
									v-model="state.exercise"
									:items="exercisesDB"
									placeholder="Choose an exercise..."
									class="w-full"
									:ui="{ base: 'bg-bg-tertiary!' }"
								/>
							</UFormField>

							<div class="flex gap-4 md:gap-6">
								<UFormField
									name="startDate"
									class="flex-1"
									label="DURATION (MIN)"
								>
									<UInputNumber
										v-model="state.duration"
										class="w-full"
									/>
								</UFormField>

								<UFormField
									name="endDate"
									class="flex-1"
									label="BPM"
								>
									<UInputNumber
										v-model="state.BPM"
										class="w-full"
									/>
								</UFormField>
							</div>

							<UFormField
								name="description"
								class="w-full"
								label="Description"
							>
								<UTextarea
									v-model="state.notes"
									autoresize
									placeholder="How did the session feel? Any breakthrough moments?"
									class="w-full"
									:ui="{ base: 'bg-bg-tertiary!' }"
								/>
							</UFormField>

							<!-- Form Actions -->
							<div class="flex items-center gap-4">
								<UButton
									type="button"
									label="Cancel"
									variant="soft"
								/>
								<UButton type="submit" label="Save Plan" />
							</div>
						</UForm>
					</template>
				</UModal>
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
