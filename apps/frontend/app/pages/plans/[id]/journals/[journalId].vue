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

	const isCustomEntry = computed(() => {
		const type = journal.value?.journal_type;
		return type === "Application" || type === "Creativity";
	});

	const state = reactive({
		exercise: undefined as Exercise | undefined,
		custom_name: "",
		custom_description: "",
		duration: 1,
		bpm: 0,
		notes: "",
	});

	const resetState = () => {
		state.exercise = undefined;
		state.custom_name = "";
		state.custom_description = "";
		state.duration = 0;
		state.bpm = 0;
		state.notes = "";
	};

	const toast = useToast();

	const onSubmit = () => {
		if (isCustomEntry.value) {
			if (!state.custom_name.trim()) {
				toast.add({
					title: "Missing entry name",
					description: "Enter a name for the entry.",
					color: "error",
					icon: "i-lucide-alert-circle",
				});
				return;
			}
		} else {
			if (!state.exercise) {
				toast.add({
					title: "Missing exercise",
					description: "Choose an exercise before adding.",
					color: "error",
					icon: "i-lucide-alert-circle",
				});
				return;
			}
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
				...(isCustomEntry.value
					? {
							custom_name: state.custom_name,
							custom_description: state.custom_description,
						}
					: { exercise: state.exercise! }),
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

	const displayEntries = computed(() =>
		reversedExercises.value.map((entry) => ({
			title: entry.exercise?.name ?? entry.custom_name ?? "Untitled",
			description:
				entry.exercise?.description ??
				entry.custom_description ??
				"No description",
			type: entry.exercise?.study_area?.name ?? "Custom Entry",
			to: entry.exercise?.id ? getExerciseRoute(entry.exercise.id) : null,
			duration: entry.study_time,
			bpm: entry.bpm,
			notes: entry.notes,
			id: entry.id,
		})),
	);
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
							<!-- Custom entry fields for Application/Creativity -->
							<template v-if="isCustomEntry">
								<UFormField
									name="custom_name"
									class="w-full"
									label="Entry Name"
								>
									<UInput
										v-model="state.custom_name"
										placeholder="e.g. Improvisation over jazz standards"
										class="w-full"
										:ui="{ base: 'bg-bg-tertiary!' }"
									/>
								</UFormField>

								<UFormField
									name="custom_description"
									class="w-full"
									label="Description"
								>
									<UTextarea
										v-model="state.custom_description"
										autoresize
										placeholder="Describe what you worked on..."
										class="w-full"
										:ui="{ base: 'bg-bg-tertiary!' }"
									/>
								</UFormField>
							</template>

							<!-- Exercise select for other journal types -->
							<UFormField
								v-else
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
								name="notes"
								class="w-full"
								label="Notes"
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
					v-for="(entry, index) in displayEntries"
					:key="entry.id"
					v-bind="entry"
					@remove="
						journalStore.removeJournalExercise(
							parseInt(route.params.journalId as string),
							entry.id,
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
