<script setup lang="ts">
	import { CalendarDate } from "@internationalized/date";
	import type { Instrument, StudyArea } from "~/types/common";
	import type { Plan, PlanObjective } from "~/types/plans";

	const metadataStore = useMetadataStore();
	const planStore = usePlanStore();
	const router = useRouter();

	const state = reactive({
		instrument: undefined as Instrument | undefined,
		categories: [] as StudyArea[],
		startDate: new CalendarDate(2026, 11, 19) as any,
		endDate: new CalendarDate(2026, 11, 12) as any,
		objectives: [] as PlanObjective[],
	});

	const addObjective = () => {
		state.objectives?.push({
			content: "",
			is_completed: false,
		} as PlanObjective);
	};

	const removeObjective = (index: number) => {
		state.objectives?.splice(index, 1);
	};

	const onSubmit = () => {
		const planData: Omit<Plan, "id" | "created_at"> = {
			start_date: state.startDate?.toString() || "",
			end_date: state.endDate?.toString() || "",
			status: "active",
			objectives: state.objectives,
			instrument: state.instrument as Instrument,
			study_areas: state.categories as StudyArea[],
		};

		planStore.addPlan(planData);
		router.push("/plans");
	};
</script>

<template>
	<div class="space-y-7 lg:space-y-10 max-w-3xl">
		<PageHeader
			title="Add Study Plan"
			description="Define a new study plan for your Digital Studio library. Focus on clarity and flow."
		/>

		<UForm :state="state" @submit="onSubmit" class="space-y-5 lg:space-y-6">
			<!-- Form fields -->
			<!-- Row 1: Instrument & Categories -->
			<div class="flex flex-col md:flex-row gap-y-5 md:gap-6">
				<UFormField
					name="instrument"
					class="w-full md:flex-1"
					label="Instrument"
				>
					<USelectMenu
						v-model="state.instrument"
						:items="metadataStore.instruments"
						label-key="name"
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
						:items="metadataStore.studyAreas"
						label-key="name"
						multiple
						class="w-full"
					/>
				</UFormField>
			</div>

			<!-- Row 2: Dates -->
			<div class="flex gap-4 md:gap-6">
				<UFormField name="startDate" class="flex-1" label="Start Date">
					<UInputDate v-model="state.startDate" class="w-full">
						<template #trailing>
							<UPopover>
								<UButton
									color="neutral"
									variant="link"
									size="sm"
									icon="i-lucide-calendar"
									aria-label="Select a date"
									class="px-0"
								/>

								<template #content>
									<UCalendar
										v-model="state.startDate"
										class="p-2"
									/>
								</template>
							</UPopover>
						</template>
					</UInputDate>
				</UFormField>

				<UFormField name="endDate" class="flex-1" label="End Date">
					<UInputDate v-model="state.endDate" class="w-full">
						<template #trailing>
							<UPopover>
								<UButton
									color="neutral"
									variant="link"
									size="sm"
									icon="i-lucide-calendar"
									aria-label="Select a date"
									class="px-0"
								/>

								<template #content>
									<UCalendar
										v-model="state.endDate"
										class="p-2"
									/>
								</template>
							</UPopover>
						</template>
					</UInputDate>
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
						class="flex items-center gap-4 bg-bg-secondary p-4 rounded-xl border-l-4 border-bg-tertiary"
					>
						<span
							class="text-2xl lg:text-3xl font-black text-bg-tertiary select-none"
						>
							{{ String(Number(index) + 1).padStart(2, "0") }}
						</span>

						<input
							v-model="obj.content"
							placeholder="Enter objective"
						/>

						<UButton
							variant="ghost"
							icon="i-lucide-trash-2"
							@click="removeObjective(Number(index))"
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
