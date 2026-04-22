<script setup lang="ts">
	import type { BaseEntity, StudyArea } from "~/types/common";
	import type {
		Exercise,
		ExerciseStep,
		ExerciseTip,
		SubStep,
	} from "~/types/exercises";

	const metadataStore = useMetadataStore();
	const exerciseStore = useExerciseStore();
	const router = useRouter();

	const studyAreas = computed(() => metadataStore.studyAreas);

	const state = reactive({
		name: "",
		studyArea: undefined as StudyArea | undefined,
		description: "",
		steps: [{ content: "", sub_steps: [] }] as (Omit<
			ExerciseStep,
			"order_number"
		> & {
			sub_steps: Omit<SubStep, "order_number">[];
		})[],
		tips: [] as Omit<
			ExerciseTip,
			keyof BaseEntity | "order_number" | "exercise_id"
		>[],
	});

	const addStep = () => {
		state.steps.push({ content: "", sub_steps: [] });
	};

	const removeStep = (index: number) => {
		state.steps.splice(index, 1);
	};

	const removeSubStep = (stepIndex: number, subIndex: number) => {
		const step = state.steps[stepIndex];
		if (step && step.sub_steps) {
			step.sub_steps.splice(subIndex, 1);
		}
	};

	const onSubStepKeydown = (stepIndex: number, event: KeyboardEvent) => {
		const target = event.target as HTMLInputElement;
		const val = target.value.trim();
		const step = state.steps[stepIndex];
		if (val && step) {
			step.sub_steps.push({ content: val });
			target.value = "";
		}
	};

	const onSubStepBlur = (stepIndex: number, event: FocusEvent) => {
		const target = event.target as HTMLInputElement;
		const val = target.value.trim();
		const step = state.steps[stepIndex];
		if (val && step) {
			step.sub_steps.push({ content: val });
			target.value = "";
		}
	};

	const removeTip = (index: number) => {
		state.tips.splice(index, 1);
	};

	const onTipKeydown = (event: KeyboardEvent) => {
		const target = event.target as HTMLInputElement;
		const val = target.value.trim();
		if (val) {
			state.tips.push({ content: val });
			target.value = "";
		}
	};

	const onTipBlur = (event: FocusEvent) => {
		const target = event.target as HTMLInputElement;
		const val = target.value.trim();
		if (val) {
			state.tips.push({ content: val });
			target.value = "";
		}
	};

	const onSubmit = async () => {
		if (!state.studyArea) return;

		const exerciseData: Omit<Exercise, "id" | "data_creare"> = {
			name: state.name,
			description: state.description,
			study_area: state.studyArea,
			ai_generated: false,
			// Add order numbers back in during mapping
			steps: state.steps.map((s, idx) => ({
				...s,
				order_number: idx + 1,
				sub_steps: s.sub_steps?.map((ss, ssIdx) => ({
					...ss,
					order_number: ssIdx + 1,
				})),
			})),
			tips: state.tips.map((t, idx) => ({
				...t,
				id: 0,
				data_creare: new Date().toISOString(),
				order_number: idx + 1,
				exercise_id: 0,
			})),
		};

		exerciseStore.addExercise(exerciseData);
		router.push("/exercises");
	};
</script>

<template>
	<div class="space-y-7 lg:space-y-10 max-w-3xl">
		<PageHeader
			title="Add New Exercise"
			description="Define a new practice routine. Focus on clarity and flow."
		/>

		<UForm :state="state" @submit="onSubmit" class="space-y-5 lg:space-y-6">
			<div class="flex flex-col md:flex-row gap-y-5 md:gap-6">
				<UFormField name="name" class="w-full md:flex-2" label="Name">
					<UInput
						v-model="state.name"
						placeholder="e.g. Pentatonic Flow Mastery"
						class="w-full"
					/>
				</UFormField>
				<UFormField
					name="studyArea"
					class="w-full md:flex-1"
					label="Category"
				>
					<USelectMenu
						v-model="state.studyArea"
						:items="studyAreas"
						label-key="denumire"
						class="w-full"
					/>
				</UFormField>
			</div>

			<UFormField name="description" class="w-full" label="Description">
				<UTextarea
					v-model="state.description"
					autoresize
					placeholder="Enter description"
					class="w-full"
				/>
			</UFormField>

			<div class="space-y-2">
				<div class="flex items-center justify-between">
					<div class="pl-4 border-l-4 border-secondary py-1">
						<h3>How to do it</h3>
					</div>

					<UButton
						variant="ghost"
						icon="i-lucide-plus-circle"
						label="Add Step"
						@click="addStep"
						class="text-secondary"
					/>
				</div>

				<div class="space-y-3">
					<div
						v-for="(step, index) in state.steps"
						:key="index"
						class="bg-bg-secondary p-4 rounded-xl border-l-4 border-bg-tertiary"
					>
						<!-- Create a step -->
						<div class="flex items-center md:items-center gap-4">
							<span
								class="text-2xl lg:text-3xl font-black text-bg-tertiary select-none"
							>
								{{ index > 8 ? index + 1 : "0" + (index + 1) }}
							</span>

							<input
								v-model="step.content"
								placeholder="Enter step"
							/>

							<UButton
								variant="ghost"
								icon="i-lucide-trash-2"
								@click="removeStep(index)"
								class="text-text-grey hover:text-red-400"
							/>
						</div>

						<div
							class="ml-[0.8rem] lg:ml-4 pl-3 lg:pl-4 border-l-2 border-bg-tertiary mt-2 space-y-2"
						>
							<!-- Display existing substeps -->
							<div
								v-for="(subStep, subIndex) in step.sub_steps"
								:key="subIndex"
								class="flex items-center gap-3 group"
							>
								<span
									class="text-text-grey text-lg leading-none pt-[0.1rem]"
									>•</span
								>
								<input v-model="subStep.content" />
								<UButton
									variant="ghost"
									icon="i-lucide-x"
									size="xs"
									class="text-text-grey hover:text-red-400 p-1"
									@click="removeSubStep(index, subIndex)"
								/>
							</div>

							<!-- Create a new substep -->
							<div class="flex items-center gap-3">
								<span
									class="text-text-grey text-lg leading-none pt-[0.1rem]"
									>•</span
								>
								<input
									placeholder="Add a detail..."
									@keydown.enter.prevent="
										onSubStepKeydown(index, $event)
									"
									@blur="onSubStepBlur(index, $event)"
								/>
							</div>
						</div>
					</div>
				</div>
			</div>

			<div class="space-y-4">
				<div class="pl-4 border-l-4 border-tertiary py-1">
					<h3>Tips</h3>
				</div>

				<div
					class="bg-bg-secondary/20 border border-bg-secondary p-5 rounded-xl flex flex-col gap-4 shadow-sm"
				>
					<div
						v-for="(tip, index) in state.tips"
						:key="index"
						class="flex items-center gap-3 group"
					>
						<UIcon
							name="i-lucide-lightbulb"
							class="text-tertiary size-5"
						/>
						<input v-model="tip.content" />
						<UButton
							variant="ghost"
							icon="i-lucide-x"
							size="xs"
							class="text-text-grey hover:text-red-400 p-1"
							@click="removeTip(index)"
						/>
					</div>

					<div class="flex items-center gap-3">
						<UIcon
							name="i-lucide-lightbulb"
							class="text-tertiary size-5"
						/>
						<input
							placeholder="Add another tip for success..."
							@keydown.enter.prevent="onTipKeydown($event)"
							@blur="onTipBlur($event)"
						/>
					</div>
				</div>
			</div>

			<!-- Form Actions -->
			<div class="flex items-center gap-4">
				<UButton type="button" label="Cancel" variant="soft" />
				<UButton type="submit" label="Save Exercise" />
			</div>
		</UForm>
	</div>
</template>
