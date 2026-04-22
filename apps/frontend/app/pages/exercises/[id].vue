<script setup lang="ts">
	const exerciseStore = useExerciseStore();
	const exercise = exerciseStore.getExerciseById(
		Number(useRoute().params.id),
	);

	if (!exercise) {
		throw createError({
			statusCode: 404,
			statusMessage: "Exercise not found",
		});
	}
</script>

<template>
	<div class="space-y-7 lg:space-y-10 max-w-4xl">
		<!-- Header Section -->
		<div class="space-y-1 lg:space-y-3">
			<h1>{{ exercise.name }}</h1>
			<div class="flex items-center gap-3 lg:gap-4">
				<!-- <Label :type="exercise.instrument" /> -->
				<Label :type="exercise.study_area.denumire" />
				<p class="text-sm lg:text-base text-text-grey">
					Created at {{ exercise.data_creare }}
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
				<li
					class="pl-2"
					v-for="(step, index) in exercise.steps"
					:key="index"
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
				</li>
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
				<li
					class="flex items-center gap-2"
					v-for="(tip, index) in exercise.tips"
					:key="index"
				>
					<div class="flex justify-center w-6 lg:w-7 shrink-0">
						<UIcon
							name="i-lucide:circle-check"
							class="size-4 lg:size-5 text-secondary"
						/>
					</div>
					<p>
						{{ tip.content }}
					</p>
				</li>
			</ul>
		</div>
	</div>
</template>
