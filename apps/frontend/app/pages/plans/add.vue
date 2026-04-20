<script setup lang="ts">
	import { reactive } from "vue";
	import { CalendarDate } from "@internationalized/date";

	const categories = [
		"Rhythm",
		"Lead",
		"Theory",
		"Ear Training",
		"Repertoire",
	];

	const instruments = ["Guitar", "Piano", "Bass", "Drums", "Vocals"];

	const state = reactive({
		instrument: "Guitar",
		categories: ["Rhythm"],
		startDate: new CalendarDate(2024, 11, 19) as any,
		endDate: new CalendarDate(2024, 11, 12) as any,
		objectives: ["Learn pentatonic scale"],
	});

	const addObjective = () => {
		state.objectives.push("");
	};

	const removeObjective = (index: number) => {
		state.objectives.splice(index, 1);
	};

	const onSubmit = (event: any) => {
		console.log("Form submitted", event.data);
	};
</script>

<template>
	<div class="space-y-7 lg:space-y-10 max-w-3xl">
		<PageHeader
			title="Add Study Plan"
			description="Define a new study plan for your Digital Studio library. Focus on clarity and flow."
		/>

		<UForm :state="state" @submit="onSubmit" class="space-y-8 lg:space-y-6">
			<!-- Form fields -->
			<!-- Row 1: Instrument & Categories -->
			<div class="flex flex-col md:flex-row gap-y-8 md:gap-6">
				<UFormField
					name="instrument"
					class="w-full md:flex-1"
					label="Instrument"
				>
					<USelectMenu
						v-model="state.instrument"
						:items="instruments"
						class="w-full"
					/>
				</UFormField>

				<UFormField
					name="categories"
					class="w-full md:flex-2"
					label="Categories"
				>
					<USelectMenu
						v-model="state.categories"
						:items="categories"
						multiple
						class="w-full"
					/>
				</UFormField>
			</div>

			<!-- Row 2: Dates -->
			<div class="flex gap-4 md:gap-6">
				<UFormField name="startDate" class="flex-1" label="Start Date">
					<UInputDate v-model="state.startDate" class="w-full" />
				</UFormField>

				<UFormField name="endDate" class="flex-1" label="End Date">
					<UInputDate v-model="state.endDate" class="w-full" />
				</UFormField>
			</div>

			<!-- Objectives Section -->
			<div class="space-y-2">
				<div class="flex items-center justify-between">
					<div class="pl-4 border-l-4 border-secondary py-1">
						<h3>Objectives</h3>
					</div>

					<UButton
						variant="ghost"
						icon="i-lucide-plus-circle"
						label="Add Objective"
						@click="addObjective"
						class="text-secondary"
					/>
				</div>

				<div class="space-y-3">
					<div
						v-for="(obj, index) in state.objectives"
						:key="index"
						class="flex items-center gap-4 bg-bg-secondary p-4 rounded-xl border-l-4 border-bg-tertiary shadow-sm"
					>
						<span
							class="text-2xl lg:text-3xl font-black text-bg-tertiary select-none"
						>
							{{ index > 9 ? index + 1 : "0" + (index + 1) }}
						</span>

						<input
							v-model="state.objectives[index]"
							class="flex-1 bg-transparent border-none focus:ring-0 text-white font-medium placeholder-text-grey"
							placeholder="Enter objective"
						/>

						<UButton
							variant="ghost"
							icon="i-lucide-trash-2"
							@click="removeObjective(index)"
							class="text-text-grey hover:text-red-400"
						/>
					</div>
				</div>
			</div>

			<!-- Form Actions -->
			<div class="flex items-center gap-4">
				<UButton type="button" label="Cancel" variant="soft" />
				<UButton type="submit" label="Save Plan" />
			</div>
		</UForm>
	</div>
</template>
