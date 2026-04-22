import type { Instrument, StudyArea } from "~/types/common";

export const useMetadataStore = defineStore("metadata", () => {
	const instruments = ref<Instrument[]>([
		{ id: 1, denumire: "Guitar" },
		{ id: 2, denumire: "Piano" },
		{ id: 3, denumire: "Drums" },
		{ id: 4, denumire: "Bass" },
	]);

	const studyAreas = ref<StudyArea[]>([
		{ id: 1, denumire: "Technique" },
		{ id: 2, denumire: "Rhythm" },
		{ id: 3, denumire: "Theory" },
		{ id: 4, denumire: "Fretboard Knowledge" },
	]);

	const getInstrumentName = computed(() => {
		return (id: number) =>
			instruments.value.find((i) => i.id === id)?.denumire ||
			"Unknown Instrument";
	});

	const getStudyAreaName = computed(() => {
		return (id: number) =>
			studyAreas.value.find((a) => a.id === id)?.denumire ||
			"Unknown Area";
	});

	return {
		instruments,
		studyAreas,
		getInstrumentName,
		getStudyAreaName,
	};
});
