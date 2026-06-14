<script setup lang="ts">
	import { motion } from "motion-v";
	import { CalendarDate } from "@internationalized/date";
	import type { DateValue } from "@internationalized/date";
	import type { Instrument, StudyArea } from "~/types/common";
	import type { Plan } from "~/types/plans";

	export interface PlanFormState {
		instrument: Instrument | undefined;
		categories: StudyArea[];
		startDate: any;
		endDate: any;
		objectives: { objective: string; is_completed: boolean }[];
	}

	const props = defineProps<{
		plan?: Plan;
		loading?: boolean;
	}>();

	const emit = defineEmits<{
		(e: "submit", state: PlanFormState): void;
	}>();

	const metadataStore = useMetadataStore();

	const toCalendarDate = (dateStr?: string) => {
		if (!dateStr) return undefined;
		const d = new Date(dateStr);
		return new CalendarDate(d.getFullYear(), d.getMonth() + 1, d.getDate());
	};

	const today = new Date();
	const defaultDate = new CalendarDate(
		today.getFullYear(),
		today.getMonth() + 1,
		today.getDate(),
	);

	const state = reactive<PlanFormState>({
		instrument: props.plan?.instrument ?? undefined,
		categories: props.plan?.study_areas ?? [],
		startDate: toCalendarDate(props.plan?.start_date) ?? defaultDate,
		endDate: toCalendarDate(props.plan?.end_date) ?? defaultDate,
		objectives: props.plan?.objectives?.length
			? props.plan.objectives.map((o) => ({
					objective: o.objective,
					is_completed: o.is_completed,
				}))
			: [],
	});

	// Re-populate form when the plan prop changes (e.g. async fetch)
	watch(
		() => props.plan,
		(p) => {
			if (!p) return;
			state.instrument = p.instrument;
			state.categories = p.study_areas ?? [];
			state.startDate = toCalendarDate(p.start_date) ?? state.startDate;
			state.endDate = toCalendarDate(p.end_date) ?? state.endDate;
			state.objectives = p.objectives?.length
				? p.objectives.map((o) => ({
						objective: o.objective,
						is_completed: o.is_completed,
					}))
				: [];
		},
	);

	// Synchronize endDate when startDate changes
	watch(
		() => state.startDate,
		(newStartDate) => {
			if (newStartDate && state.endDate.compare(newStartDate) < 0) {
				state.endDate = newStartDate;
			}
		},
	);

	const toast = useToast();
	const router = useRouter();

	const addObjective = () => {
		state.objectives.push({
			objective: "",
			is_completed: false,
		});
	};

	const removeObjective = (index: number) => {
		state.objectives.splice(index, 1);
	};

	const onSubmit = () => {
		if (!state.instrument) {
			toast.add({
				title: "Missing instrument",
				description: "Select an instrument before saving.",
				color: "error",
				icon: "i-lucide-alert-circle",
			});
			return;
		}
		if (state.categories.length === 0) {
			toast.add({
				title: "Missing categories",
				description: "Select at least one category before saving.",
				color: "error",
				icon: "i-lucide-alert-circle",
			});
			return;
		}
		if (state.endDate.compare(state.startDate) < 0) {
			toast.add({
				title: "Invalid dates",
				description: "End date cannot be before start date.",
				color: "error",
				icon: "i-lucide-alert-circle",
			});
			return;
		}
		if (
			state.objectives.length === 0 ||
			state.objectives.some((o) => !o.objective.trim())
		) {
			toast.add({
				title: "Invalid objectives",
				description:
					"Add at least one objective and make sure none are empty.",
				color: "error",
				icon: "i-lucide-alert-circle",
			});
			return;
		}
		emit("submit", state);
	};

	const isEndDateUnavailable = (date: DateValue) => {
		if (!state.startDate) return false;
		return date.compare(state.startDate) < 0;
	};
</script>

<template>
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
				<UInputDate
					v-model="state.endDate"
					:is-date-unavailable="isEndDateUnavailable"
					class="w-full"
				>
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
									:is-date-unavailable="isEndDateUnavailable"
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
				<motion.div
					v-for="(obj, index) in state.objectives"
					:key="index"
					class="flex items-center gap-4 bg-bg-secondary p-4 rounded-xl border-l-4 border-bg-tertiary"
					:initial="{ opacity: 0, x: -10 }"
					:animate="{ opacity: 1, x: 0 }"
					:transition="{ duration: 0.25, delay: index * 0.05 }"
				>
					<span
						class="text-2xl lg:text-3xl font-black text-bg-tertiary select-none"
					>
						{{ String(Number(index) + 1).padStart(2, "0") }}
					</span>

					<input
						v-model="obj.objective"
						placeholder="Enter objective"
					/>

					<UButton
						variant="ghost"
						icon="i-lucide-trash-2"
						@click="removeObjective(Number(index))"
						class="text-text-grey hover:text-red-400"
					/>
				</motion.div>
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
			<UButton type="submit" label="Save Plan" :loading="loading" />
		</div>
	</UForm>
</template>
