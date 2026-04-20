<script setup lang="ts">
	import { reactive } from "vue";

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
		startDate: "11/19/2024",
		endDate: "11/12/2024",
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

		<UForm :state="state" @submit="onSubmit" class="space-y-8">
			<!-- Form fields -->
			<div class="space-y-6">
				<!-- Row 1: Instrument & Categories -->
				<div class="flex flex-col md:flex-row gap-6">
					<UFormField name="instrument" class="w-full md:w-1/3">
						<template #label>
							<span
								class="text-xs font-bold uppercase tracking-widest text-text-grey"
								>Instrument</span
							>
						</template>
						<USelectMenu
							v-model="state.instrument"
							:items="instruments"
							size="xl"
							class="w-full"
							:ui="{
								base: 'bg-bg-secondary border border-bg-tertiary min-h-[3rem]',
							}"
						/>
					</UFormField>

					<UFormField name="categories" class="w-full md:flex-1">
						<template #label>
							<span
								class="text-xs font-bold uppercase tracking-widest text-text-grey"
								>Categories</span
							>
						</template>
						<USelectMenu
							v-model="state.categories"
							:items="categories"
							multiple
							size="xl"
							class="w-full"
							:ui="{
								base: 'bg-bg-secondary border border-bg-tertiary min-h-[3rem]',
							}"
						/>
					</UFormField>
				</div>

				<!-- Row 2: Dates -->
				<div class="flex gap-4 md:gap-6">
					<UFormField name="startDate" class="flex-1">
						<template #label>
							<span
								class="text-xs font-bold uppercase tracking-widest text-text-grey"
								>Start Date</span
							>
						</template>
						<UInput
							v-model="state.startDate"
							size="xl"
							class="w-full"
							:ui="{
								base: 'bg-bg-secondary border border-bg-tertiary focus:ring-1 focus:ring-primary h-12',
							}"
						/>
					</UFormField>

					<UFormField name="endDate" class="flex-1">
						<template #label>
							<span
								class="text-xs font-bold uppercase tracking-widest text-text-grey"
								>End Date</span
							>
						</template>
						<UInput
							v-model="state.endDate"
							size="xl"
							class="w-full"
							:ui="{
								base: 'bg-bg-secondary border border-bg-tertiary focus:ring-1 focus:ring-primary h-12',
							}"
						/>
					</UFormField>
				</div>
			</div>

			<!-- Objectives Section -->
			<div class="space-y-4 pt-4">
				<div class="flex items-center justify-between">
					<div class="flex items-center gap-3">
						<div class="w-1 h-6 bg-secondary rounded-full"></div>
						<h2 class="m-0 text-white font-bold text-xl">
							Objectives
						</h2>
					</div>
					<UButton
						variant="ghost"
						icon="i-lucide-plus-circle"
						label="Add Objective"
						@click="addObjective"
						class="text-secondary hover:text-white hover:bg-bg-tertiary"
					/>
				</div>

				<div class="space-y-3">
					<div
						v-for="(obj, index) in state.objectives"
						:key="index"
						class="flex items-center gap-4 bg-bg-secondary p-4 lg:p-5 rounded-xl border border-bg-tertiary shadow-sm"
					>
						<span
							class="text-2xl lg:text-3xl font-black text-bg-tertiary select-none"
						>
							0{{ index + 1 }}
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
			<div class="flex items-center gap-4 pt-6">
				<UButton
					type="button"
					label="Cancel"
					variant="soft"
					class="bg-bg-tertiary hover:bg-bg-tertiary/80 text-white px-8 py-3 rounded-xl font-semibold transition-colors"
				/>
				<UButton
					type="submit"
					label="Save Plan"
					class="bg-primary hover:bg-primary/90 text-white px-8 py-3 rounded-xl font-semibold transition-colors"
				/>
			</div>
		</UForm>
	</div>
</template>
