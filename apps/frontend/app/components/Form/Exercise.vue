<script setup lang="ts">
	import { motion } from "motion-v";
	import type { StudyArea } from "~/types/common";
	import type { Exercise } from "~/types/exercises";

	export interface ExerciseFormState {
		name: string;
		studyArea: StudyArea | undefined;
		description: string;
		steps: {
			content: string;
			sub_steps: { content: string }[];
		}[];
		tips: { content: string }[];
	}

	const props = defineProps<{
		exercise?: Exercise;
		loading?: boolean;
	}>();

	const emit = defineEmits<{
		(e: "submit", state: ExerciseFormState): void;
	}>();

	const metadataStore = useMetadataStore();
	const studyAreas = computed(() => metadataStore.studyAreas);
	const router = useRouter();

	const state = reactive<ExerciseFormState>({
		name: props.exercise?.name ?? "",
		studyArea: props.exercise?.study_area ?? undefined,
		description: props.exercise?.description ?? "",
		steps: props.exercise?.steps?.length
			? props.exercise.steps.map((s) => ({
					content: s.content,
					sub_steps: (s.sub_steps ?? []).map((ss) => ({
						content: ss.content,
					})),
				}))
			: [{ content: "", sub_steps: [] }],
		tips: props.exercise?.exercise_tips?.length
			? props.exercise.exercise_tips.map((t) => ({ content: t.content }))
			: [],
	});

	// Re-populate form when the exercise prop changes (e.g. async fetch)
	watch(
		() => props.exercise,
		(ex) => {
			if (!ex) return;
			state.name = ex.name;
			state.studyArea = ex.study_area ?? undefined;
			state.description = ex.description;
			state.steps = ex.steps?.length
				? ex.steps.map((s) => ({
						content: s.content,
						sub_steps: (s.sub_steps ?? []).map((ss) => ({
							content: ss.content,
						})),
					}))
				: [{ content: "", sub_steps: [] }];
			state.tips = ex.exercise_tips?.length
				? ex.exercise_tips.map((t) => ({ content: t.content }))
				: [];
		},
	);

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

	const toast = useToast();

	const onSubmit = () => {
		if (!state.name.trim()) {
			toast.add({
				title: "Missing name",
				description: "Enter a name for the exercise.",
				color: "error",
				icon: "i-lucide-alert-circle",
			});
			return;
		}
		if (!state.studyArea) {
			toast.add({
				title: "Missing category",
				description: "Select a category before saving.",
				color: "error",
				icon: "i-lucide-alert-circle",
			});
			return;
		}
		if (!state.description.trim()) {
			toast.add({
				title: "Missing description",
				description: "Add a description for the exercise.",
				color: "error",
				icon: "i-lucide-alert-circle",
			});
			return;
		}
		if (
			state.steps.length === 0 ||
			state.steps.some((s) => !s.content.trim())
		) {
			toast.add({
				title: "Invalid steps",
				description:
					"Add at least one step and make sure none are empty.",
				color: "error",
				icon: "i-lucide-alert-circle",
			});
			return;
		}
		emit("submit", state);
	};
</script>

<template>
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
					label-key="name"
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
				<motion.div
					v-for="(step, index) in state.steps"
					:key="index"
					class="bg-bg-secondary p-4 rounded-xl border-l-4 border-bg-tertiary"
					:initial="{ opacity: 0, x: -10 }"
					:animate="{ opacity: 1, x: 0 }"
					:transition="{ duration: 0.25, delay: index * 0.05 }"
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
				</motion.div>
			</div>
		</div>

		<div class="space-y-4">
			<div class="pl-4 border-l-4 border-tertiary py-1">
				<h3>Tips</h3>
			</div>

			<div
				class="bg-bg-secondary/20 border border-bg-secondary p-5 rounded-xl flex flex-col gap-4 shadow-sm"
			>
				<motion.div
					v-for="(tip, index) in state.tips"
					:key="index"
					class="flex items-center gap-3 group"
					:initial="{ opacity: 0, x: -10 }"
					:animate="{ opacity: 1, x: 0 }"
					:transition="{ duration: 0.2, delay: index * 0.04 }"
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
				</motion.div>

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
			<UButton
				type="button"
				label="Cancel"
				variant="soft"
				@click="router.back()"
			/>
			<UButton type="submit" label="Save Exercise" :loading="loading" />
		</div>
	</UForm>
</template>
