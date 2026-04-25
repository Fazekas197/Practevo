<script setup lang="ts">
	import type { Exercise } from "~/types/exercises";

	const open = ref(false);
	const journalStore = useJournalStore();
	const exerciseStore = useExerciseStore();
	const planStore = usePlanStore();
	const route = useRoute();

	const plan = planStore.getPlanById(parseInt(route.params.id as string));

	const journal = computed(() =>
		journalStore.getJournalById(parseInt(route.params.journalId as string)),
	);

	const isModalOpen = ref(false);

	const state = reactive({
		exercise: undefined as Exercise | undefined,
		duration: 1,
		bpm: 0,
		notes: "",
	});

	const resetState = () => {
		state.exercise = undefined;
		state.duration = 0;
		state.bpm = 0;
		state.notes = "";
	};

	const toast = useToast();

	const onSubmit = () => {
		if (!state.exercise) {
			toast.add({
				title: "Missing exercise",
				description: "Choose an exercise before adding.",
				color: "error",
				icon: "i-lucide-alert-circle",
			});
			return;
		}
		if (!state.duration || state.duration <= 0) {
			toast.add({
				title: "Invalid duration",
				description: "Duration must be greater than 0.",
				color: "error",
				icon: "i-lucide-alert-circle",
			});
			return;
		}
		journalStore.addJournalExercise(
			parseInt(route.params.journalId as string),
			{
				exercise: state.exercise!,
				notes: state.notes,
				study_time: state.duration,
				bpm: state.bpm,
			},
		);
		isModalOpen.value = false;
		resetState();
	};

	const reversedExercises = computed(() => {
		return [...(journal.value?.journal_exercises ?? [])].reverse();
	});
</script>

<template>
	<div class="space-y-7 lg:space-y-10">
		<!-- Header Section -->
		<div class="space-y-4 lg:space-y-5">
			<p
				class="font-extrabold lg:font-bold text-secondary uppercase tracking-[0.15em]"
			>
				Current Plan: {{ plan?.instrument?.name }} Plan
			</p>
			<h1 class="text-text">Session: {{ journal?.created_at }}</h1>

			<div class="flex items-center gap-2 lg:gap-3">
				<Label :type="journal?.journal_type ?? ''" />

				<div class="flex items-center gap-1 text-text-grey">
					<UIcon name="i-lucide-clock" class="size-4.5 shrink-0" />
					<p class="text-text-grey">
						Total Duration: {{ journal?.total_time }}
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
				<UButton
					icon="i-lucide-plus"
					label="New Entry"
					class="w-fit rounded-xl px-8! py-2! font-semibold"
					@click="isModalOpen = true"
				/>

				<UModal
					title="Add Exercise in Session"
					close-icon="i-lucide-x"
					v-model:open="isModalOpen"
				>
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
									:items="exerciseStore.exercises"
									label-key="name"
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
										:min="1"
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
										v-model="state.bpm"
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
								<UButton type="submit" label="Add Exercise" />
							</div>
						</UForm>
					</template>
				</UModal>
			</div>

			<div class="space-y-4 lg:space-y-6 max-w-4xl">
				<ExerciseJournalCard
					v-for="(exercise, index) in reversedExercises"
					:key="exercise.id"
					:title="exercise.exercise.name"
					:type="exercise.exercise.study_area.name"
					:description="exercise.exercise.description"
					:duration="exercise.study_time"
					:bpm="exercise.bpm"
					:notes="exercise.notes"
					:to="getExerciseRoute(exercise.exercise.id)"
					@remove="
						journalStore.removeJournalExercise(
							parseInt(route.params.journalId as string),
							exercise.id,
						)
					"
				/>
			</div>
		</div>

		<UModal
			v-model:open="open"
			close-icon="i-lucide-x"
			title="Delete exercise"
		>
			<UButton
				color="error"
				class="lg:w-fit px-15"
				icon="i-lucide:trash-2"
				>Delete</UButton
			>
			<template #body>
				<div class="text-center">
					<h2>Are you sure you want to delete this exercise?</h2>
					<h3 class="text-text-grey">This action can't be undone.</h3>
				</div>
				<div class="flex items-center gap-4 mt-8">
					<UButton label="Cancel" @click="open = false" />
					<UButton
						label="Delete"
						color="error"
						@click="
							journalStore.deleteJournal(
								parseInt(route.params.journalId as string),
							);
							navigateTo(`/plans/${route.params.id}`);
						"
					/>
				</div>
			</template>
		</UModal>
	</div>
</template>
