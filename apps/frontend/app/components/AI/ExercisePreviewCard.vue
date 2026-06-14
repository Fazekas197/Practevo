<script setup lang="ts">
	import { motion } from "motion-v";
	import type { CreateExercisePayload } from "~/types/exercises";

	const props = defineProps<{
		jsonString: string;
	}>();

	const exerciseStore = useExerciseStore();
	const metadataStore = useMetadataStore();
	const toast = useToast();

	const payload = computed<CreateExercisePayload | null>(() => {
		try {
			const start = props.jsonString.indexOf("{");
			const end = props.jsonString.lastIndexOf("}");
			if (start !== -1 && end !== -1 && end >= start) {
				const jsonOnly = props.jsonString.substring(start, end + 1);
				return JSON.parse(jsonOnly);
			}
			return JSON.parse(props.jsonString);
		} catch (e) {
			return null;
		}
	});

	const isSaving = ref(false);
	const hasSaved = ref(false);

	const handleSave = async () => {
		if (!payload.value || isSaving.value || hasSaved.value) return;

		isSaving.value = true;
		try {
			await exerciseStore.addExercise(payload.value);
			hasSaved.value = true;
			toast.add({
				title: "Exercise Saved",
				description: "The exercise has been added to your library.",
				icon: "i-lucide-check-circle",
			});
		} catch (e) {
			toast.add({
				title: "Failed to save",
				description: "Could not save the exercise. Please try again.",
				color: "error",
				icon: "i-lucide-x-circle",
			});
		} finally {
			isSaving.value = false;
		}
	};
</script>

<template>
	<!-- Fallback if JSON is invalid or still streaming -->
	<div v-if="!payload" class="ai-response">
		<Comark :markdown="jsonString" />
	</div>

	<!-- Rendered Exercise Card -->
	<motion.div
		v-else
		class="ai-response border border-border rounded-xl p-4 lg:p-5 bg-bg-secondary space-y-4 max-w-2xl text-left"
		:initial="{ opacity: 0, scale: 0.95 }"
		:animate="{ opacity: 1, scale: 1 }"
		:transition="{ duration: 0.35 }"
	>
		<!-- Header -->
		<div class="space-y-2">
			<h3 class="font-bold text-text m-0 text-lg!">
				{{ payload.name }}
			</h3>
			<div class="flex items-center gap-2">
				<Label
					:type="
						metadataStore.getStudyAreaName(payload.studyAreaId) ??
						'Uncategorized'
					"
				/>
			</div>
		</div>

		<!-- Description -->
		<div
			class="pl-3 border-l-2 border-secondary py-1"
			v-if="payload.description"
		>
			<p class="italic text-text-secondary m-0 text-sm!">
				{{ payload.description }}
			</p>
		</div>

		<!-- How to do it -->
		<div class="space-y-2">
			<h4 class="font-semibold text-text m-0">How to do it</h4>
			<ol
				class="list-decimal pl-5 space-y-2 marker:text-secondary text-text-secondary m-0 text-[0.9375rem]!"
			>
				<li
					class="pl-1"
					v-for="(step, index) in payload.steps"
					:key="index"
				>
					<p class="m-0 text-[0.9375rem]!">{{ step.content }}</p>
					<ul
						v-if="step.sub_steps?.length"
						class="list-[circle] pl-4 mt-1 space-y-1 marker:text-text-grey text-text-grey"
					>
						<li
							class="pl-1"
							v-for="(subStep, subIndex) in step.sub_steps"
							:key="subIndex"
						>
							<p class="m-0 text-[0.9375rem]!">
								{{ subStep.content }}
							</p>
						</li>
					</ul>
				</li>
			</ol>
		</div>

		<!-- Tips -->
		<div class="space-y-2" v-if="payload.tips?.length">
			<div class="flex items-center gap-2">
				<UIcon
					name="i-lucide-lightbulb"
					class="size-5 text-[#FF9E5E]"
				/>
				<h4 class="font-semibold text-text m-0">Tips</h4>
			</div>
			<ul class="space-y-2 m-0 pl-0">
				<li
					class="flex items-start gap-2"
					v-for="(tip, index) in payload.tips"
					:key="index"
				>
					<UIcon
						name="i-lucide:circle-check"
						class="size-4 text-secondary shrink-0 mt-0.5"
					/>
					<p class="text-text-secondary m-0 text-[0.9375rem]!">
						{{ tip }}
					</p>
				</li>
			</ul>
		</div>

		<!-- Save Button -->
		<div class="pt-2 flex justify-end">
			<UButton
				@click="handleSave"
				:loading="isSaving"
				:disabled="hasSaved"
				:icon="hasSaved ? 'i-lucide-check' : 'i-lucide-bookmark-plus'"
				:color="hasSaved ? 'success' : 'primary'"
				variant="solid"
				size="sm"
				class="rounded-lg"
			>
				{{ hasSaved ? "Saved to Library" : "Save to library" }}
			</UButton>
		</div>
	</motion.div>
</template>
