import type { Instrument, StudyArea } from "~/types/common";

export const useMetadataStore = defineStore("metadata", () => {
	const instruments = ref<Instrument[]>([
		{ id: 1, name: "Guitar" },
		{ id: 2, name: "Piano" },
		{ id: 3, name: "Drums" },
		{ id: 4, name: "Bass" },
	]);

	const studyAreas = ref<StudyArea[]>([
		{ id: 1, name: "Technique" },
		{ id: 2, name: "Rhythm" },
		{ id: 3, name: "Theory" },
		{ id: 4, name: "Fretboard Knowledge" },
	]);

	const getInstrumentName = computed(() => {
		return (id: number) =>
			instruments.value.find((i) => i.id === id)?.name ||
			"Unknown Instrument";
	});

	const getStudyAreaName = computed(() => {
		return (id: number) =>
			studyAreas.value.find((a) => a.id === id)?.name || "Unknown Area";
	});

	return {
		instruments,
		studyAreas,
		getInstrumentName,
		getStudyAreaName,
	};
});
