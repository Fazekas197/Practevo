<script setup lang="ts">
	import { motion } from "motion-v";
	const exerciseStore = useExerciseStore();
	const route = useRoute();

	const exerciseId = Number(route.params.id);
	const exercise = computed(() => exerciseStore.getExerciseById(exerciseId));

	const open = ref(false);

	// Fetch exercises if they aren't already in the store
	callOnce(() => exerciseStore.fetchExercises());

	const isDeleting = ref(false);

	// Watch for loading finish to handle 404
	watchEffect(() => {
		if (!exerciseStore.loading && !exercise.value && !isDeleting.value) {
			throw createError({
				statusCode: 404,
				statusMessage: "Exercise not found",
				fatal: true,
			});
		}
	});

	useSeoMeta({
		title: () =>
			exercise.value?.name
				? `${exercise.value.name} | Practevo`
				: "Exercise | Practevo",
		description: () =>
			exercise.value?.name
				? `View steps, tips, and details for the ${exercise.value.name} exercise.`
				: "View exercise instructions and practice tips.",
		robots: "noindex, nofollow",
		ogTitle: () =>
			exercise.value?.name
				? `${exercise.value.name} | Practevo`
				: "Exercise | Practevo",
		ogDescription: () =>
			exercise.value?.name
				? `View steps, tips, and details for the ${exercise.value.name} exercise.`
				: "View exercise instructions and practice tips.",
		ogType: "website",
		ogSiteName: "Practevo",
		twitterCard: "summary",
	});
</script>

<template>
	<motion.div
		class="space-y-7 lg:space-y-10 max-w-4xl"
		:initial="{ opacity: 0, y: 20 }"
		:animate="{ opacity: 1, y: 0 }"
		:transition="{ duration: 0.4 }"
	>
		<template v-if="exerciseStore.loading && !exercise">
			<div class="space-y-6">
				<USkeleton class="h-12 w-3/4" />
				<USkeleton class="h-6 w-1/2" />
				<USkeleton class="h-24 w-full" />
				<USkeleton class="h-48 w-full" />
			</div>
		</template>

		<template v-else-if="exercise">
			<!-- Header Section -->
			<div class="space-y-1 lg:space-y-3">
				<h1>{{ exercise.name }}</h1>
				<div class="flex items-center gap-3 lg:gap-4">
					<!-- <Label :type="exercise.instrument" /> -->
					<Label
						:type="exercise.study_area?.name ?? 'Uncategorized'"
					/>
					<p class="text-sm lg:text-base text-text-grey">
						Created at {{ formatDate(exercise.created_at) }}
					</p>
				</div>
			</div>

			<!-- Description Blockquote -->
			<div class="pl-4 border-l-4 border-secondary py-1">
				<p class="italic">
					{{ exercise.description }}
				</p>
			</div>

			<!-- How to do it Section -->
			<div class="space-y-3">
				<h2>How to do it</h2>

				<ol
					class="list-decimal pl-5 space-y-3 marker:text-secondary text-text-secondary"
				>
					<motion.li
						class="pl-2"
						v-for="(step, index) in exercise.steps"
						:key="index"
						:initial="{ opacity: 0, x: -10 }"
						:animate="{ opacity: 1, x: 0 }"
						:transition="{ duration: 0.25, delay: index * 0.05 }"
					>
						<p>{{ step.content }}</p>

						<ul
							v-if="step.sub_steps?.length"
							class="list-[circle] pl-5 marker:text-text-grey text-text-grey"
						>
							<li
								class="pl-1"
								v-for="(subStep, subIndex) in step.sub_steps"
								:key="subIndex"
							>
								<p>{{ subStep.content }}</p>
							</li>
						</ul>
					</motion.li>
				</ol>
			</div>

			<!-- Tips Section -->
			<div class="space-y-3">
				<div class="flex items-center gap-3">
					<div class="flex justify-center w-6 lg:w-7 shrink-0">
						<UIcon
							name="i-lucide-lightbulb"
							class="size-6 lg:size-7 text-[#FF9E5E]"
						/>
					</div>
					<h2>Tips</h2>
				</div>

				<ul class="space-y-3">
					<motion.li
						class="flex items-start gap-2"
						v-for="(tip, index) in exercise.exercise_tips"
						:key="index"
						:initial="{ opacity: 0, x: -10 }"
						:animate="{ opacity: 1, x: 0 }"
						:transition="{ duration: 0.25, delay: index * 0.05 }"
					>
						<div class="flex justify-center w-6 lg:w-7 shrink-0">
							<UIcon
								name="i-lucide:circle-check"
								class="size-4 lg:size-5 text-secondary mt-0.5"
							/>
						</div>
						<p>
							{{ tip.content }}
						</p>
					</motion.li>
				</ul>
			</div>

			<!-- Buttons -->
			<div class="space-x-4 space-y-2 md:space-y-0 md:flex">
				<UButton
					:to="`/exercises/${exerciseId}/edit`"
					color="primary"
					class="lg:w-fit px-15"
					icon="i-lucide:pen-line"
					>Edit</UButton
				>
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
							<h2>
								Are you sure you want to delete this exercise?
							</h2>
							<h3 class="text-text-grey">
								This action can't be undone.
							</h3>
						</div>
						<div class="flex items-center gap-4 mt-8">
							<UButton label="Cancel" @click="open = false" />
							<UButton
								label="Delete"
								color="error"
								:loading="exerciseStore.loading"
								@click="
									async () => {
										isDeleting = true;
										await exerciseStore.deleteExercise(
											exerciseId,
										);
										navigateTo('/exercises');
									}
								"
							/>
						</div>
					</template>
				</UModal>
			</div>
		</template>
	</motion.div>
</template>
