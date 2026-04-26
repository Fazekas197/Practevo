import type { Instrument, StudyArea } from "~/types/common";

export const useMetadataStore = defineStore("metadata", () => {
	const supabase = useSupabaseClient();

	const instruments = ref<Instrument[]>([]);
	const studyAreas = ref<StudyArea[]>([]);

	const fetchMetadata = async () => {
		if (instruments.value.length > 0 && studyAreas.value.length > 0) return;

		const { data, error } = await useAsyncData("app-metadata", async () => {
			const [instRes, areasRes] = await Promise.all([
				supabase.from("instruments").select("id, name"),
				supabase.from("study_areas").select("id, name"),
			]);

			if (instRes.error) throw instRes.error;
			if (areasRes.error) throw areasRes.error;

			return {
				instruments: instRes.data as Instrument[],
				studyAreas: areasRes.data as StudyArea[],
			};
		});

		if (data.value) {
			instruments.value = data.value.instruments;
			studyAreas.value = data.value.studyAreas;
		}

		if (error.value) {
			console.error("Failed to fetch metadata:", error.value);
		}
	};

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
		fetchMetadata,
	};
});
