<script setup lang="ts">
	import { motion } from "motion-v";
	import type { Exercise } from "~/types/exercises";
	import type { JournalExercise } from "~/types/journals";

	const open = ref(false);
	const journalStore = useJournalStore();
	const exerciseStore = useExerciseStore();
	const planStore = usePlanStore();
	const route = useRoute();

	const planId = parseInt(route.params.id as string);
	const journalId = parseInt(route.params.journalId as string);

	const plan = computed(() => planStore.getPlanById(planId));
	const journal = computed(() => journalStore.getJournalById(journalId));

	const isModalOpen = ref(false);
	const editingExerciseId = ref<number | null>(null);
	const isEditing = computed(() => editingExerciseId.value !== null);

	const isCustomEntry = computed(() => {
		const type = journal.value?.journal_type;
		return type === "Application" || type === "Creativity";
	});

	const state = reactive({
		exercise: undefined as Exercise | undefined,
		custom_name: "",
		custom_description: "",
		duration: 5,
		bpm: 120,
		notes: "",
	});

	const resetState = () => {
		state.exercise = undefined;
		state.custom_name = "";
		state.custom_description = "";
		state.duration = 5;
		state.bpm = 120;
		state.notes = "";
		editingExerciseId.value = null;
	};

	const openEditModal = (entry: JournalExercise) => {
		editingExerciseId.value = entry.id;

		if (isCustomEntry.value) {
			state.custom_name = entry.name ?? "";
			state.custom_description = entry.description ?? "";
		} else {
			const exercise = exerciseStore.exercises.find(
				(e) => e.id === entry.exercise_id,
			);
			state.exercise = exercise;
		}

		state.duration = entry.study_time;
		state.bpm = entry.bpm ?? 120;
		state.notes = entry.notes ?? "";
		isModalOpen.value = true;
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
		if (!state.bpm || state.bpm <= 0) {
			toast.add({
				title: "Invalid BPM",
				description: "BPM must be greater than 0.",
				color: "error",
				icon: "i-lucide-alert-circle",
			});
			return;
		}

		const payload = {
			...(isCustomEntry.value
				? {
						name: state.custom_name,
						description: state.custom_description,
					}
				: {
						exercise_id: state.exercise!.id,
						name: state.exercise!.name,
						description: state.exercise!.description,
					}),
			notes: state.notes,
			study_time: state.duration,
			bpm: state.bpm,
		};

		// Capture editing state before reset clears it
		const wasEditing = isEditing.value;
		const editingId = editingExerciseId.value;

		// Close modal immediately — store methods handle optimistic updates + rollback
		isModalOpen.value = false;
		resetState();

		if (wasEditing) {
			journalStore.updateJournalExercise(
				journalId,
				editingId!,
				payload,
			);
		} else {
			journalStore.addJournalExercise(journalId, payload);
		}
	};

	const reversedExercises = computed(() => {
		return [...(journal.value?.journal_exercises ?? [])].reverse();
	});

	const displayEntries = computed(() =>
		reversedExercises.value.map((entry) => {
			const exercise = exerciseStore.exercises.find(
				(e) => e.id === entry.exercise_id,
			);
			return {
				key: entry.client_id ?? String(entry.id),
				title: entry.name ?? "Untitled",
				description: entry.description ?? "No description",
				type: exercise?.study_area?.name ?? "Exercise",
				to: entry.exercise_id
					? getExerciseRoute(entry.exercise_id)
					: null,
				duration: entry.study_time,
				bpm: entry.bpm,
				notes: entry.notes,
				id: entry.id,
				raw: entry,
			};
		}),
	);

	// Fetch data without blocking navigation
	callOnce(() => journalStore.fetchJournals());
	callOnce(() => planStore.fetchPlans());
	callOnce(() => exerciseStore.fetchExercises());

	useSeoMeta({
		title: () =>
			journal.value
				? `${journal.value.journal_type} Session – ${formatDate(journal.value.created_at)} | Practevo`
				: "Session | Practevo",
		description: () =>
			journal.value
				? `Review exercises and notes from your ${journal.value.journal_type} practice session.`
				: "View your practice session details and logged exercises.",
		robots: "noindex, nofollow",
		ogTitle: () =>
			journal.value
				? `${journal.value.journal_type} Session – ${formatDate(journal.value.created_at)} | Practevo`
				: "Session | Practevo",
		ogDescription: () =>
			journal.value
				? `Review exercises and notes from your ${journal.value.journal_type} practice session.`
				: "View your practice session details and logged exercises.",
		ogType: "website",
		ogSiteName: "Practevo",
		twitterCard: "summary",
	});
</script>

<template>
	<motion.div
		class="space-y-7 lg:space-y-10"
		:initial="{ opacity: 0, y: 20 }"
		:animate="{ opacity: 1, y: 0 }"
		:transition="{ duration: 0.4 }"
	>
		<template v-if="journalStore.loading && !journal">
			<div class="space-y-6">
				<USkeleton class="h-6 w-1/4" />
				<USkeleton class="h-12 w-1/3" />
				<USkeleton class="h-6 w-1/5" />
				<USkeleton class="h-64 w-full mt-8" />
			</div>
		</template>
		<template v-else-if="journal">
			<!-- Header Section -->
			<div class="space-y-4 lg:space-y-5">
				<p
					class="font-extrabold lg:font-bold text-secondary uppercase tracking-[0.15em]"
				>
					Current Plan: {{ plan?.instrument?.name }} Plan
				</p>
				<h1 class="text-text">
					Session: {{ formatDate(journal?.created_at) }}
				</h1>

				<div class="flex items-center gap-2 lg:gap-3">
					<Label :type="journal?.journal_type ?? ''" />

					<div class="flex items-center gap-1 text-text-grey">
						<UIcon
							name="i-lucide-clock"
							class="size-4.5 shrink-0"
						/>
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
						v-if="!plan?.is_completed"
						icon="i-lucide-plus"
						label="New Entry"
						class="w-fit rounded-xl px-8! py-2! font-semibold"
						@click="resetState(); isModalOpen = true;"
					/>

					<UModal
						:title="isEditing ? 'Edit Exercise' : 'Add Exercise in Session'"
						close-icon="i-lucide-x"
						v-model:open="isModalOpen"
						@update:open="(val: boolean) => { if (!val) resetState(); }"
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
											:min="1"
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
									<UButton
										type="submit"
										:label="isEditing ? 'Save Changes' : 'Add Exercise'"
									/>
								</div>
							</UForm>
						</template>
					</UModal>
				</div>

				<div class="space-y-4 lg:space-y-6 max-w-4xl">
					<motion.div
						v-for="(entry, index) in displayEntries"
						:key="entry.key"
						:initial="{ opacity: 0, y: 15 }"
						:animate="{ opacity: 1, y: 0 }"
						:transition="{ duration: 0.3, delay: index * 0.05 }"
					>
						<ExerciseJournalCard
							v-bind="entry"
							:readonly="plan?.is_completed"
							@edit="openEditModal(entry.raw)"
							@remove="
								journalStore.removeJournalExercise(
									journalId,
									entry.id,
								)
							"
						/>
					</motion.div>
				</div>
			</div>

			<UModal
				v-if="!plan?.is_completed"
				v-model:open="open"
				close-icon="i-lucide-x"
				title="Delete session"
			>
				<UButton
					color="error"
					class="lg:w-fit px-15"
					icon="i-lucide:trash-2"
					>Delete</UButton
				>
				<template #body>
					<div class="text-center">
						<h2>Are you sure you want to delete this session?</h2>
						<h3 class="text-text-grey">
							This action can't be undone.
						</h3>
					</div>
					<div class="flex items-center gap-4 mt-8">
						<UButton label="Cancel" @click="() => { open = false; }" />
						<UButton
							label="Delete"
							color="error"
							:loading="journalStore.loading"
							@click="
								async () => {
									await journalStore.deleteJournal(journalId);
									navigateTo(`/plans/${route.params.id}`);
								}
							"
						/>
					</div>
				</template>
			</UModal>
		</template>
	</motion.div>
</template>
