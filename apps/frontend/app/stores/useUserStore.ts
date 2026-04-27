import type { User } from "~/types/user";

export const useUserStore = defineStore("user", () => {
	const user = ref<User | null>(null);

	const supabase = useSupabaseClient();
	const authUser = useSupabaseUser();

	const fetchUser = async () => {
		// In some Supabase/Nuxt setups, the user ID is stored in the 'sub' JWT claim instead of 'id'.
		const userId = authUser.value?.id || (authUser.value as any)?.sub;

		if (!userId) {
			user.value = null;
			return;
		}

		const { data, error } = await supabase
			.from("profiles")
			.select(
				`
				id,
				created_at,
				last_name,
				first_name,
				onboarded,
				disponibility,
				user_instruments (
					instruments (
						id,
						name
					)
				)
			`,
			)
			.eq("id", userId)
			.maybeSingle();

		if (error) {
			console.error("Error fetching user profile:", error);
			return;
		}

		if (data) {
			const userData = data as any;
			user.value = {
				id: userData.id,
				created_at: userData.created_at,
				last_name: userData.last_name,
				first_name: userData.first_name,
				onboarded: userData.onboarded,
				disponibility: userData.disponibility,
				// Extract the nested instrument objects into an array of Instruments
				user_instruments:
					userData.user_instruments
						?.map((ui: any) => ui.instruments)
						.filter(Boolean) || [],
			};
		} else {
			user.value = null;
		}
	};

	const updateUserOnboarding = async (payload: {
		first_name: string;
		last_name: string;
		disponibility: number;
		marketing: boolean;
		gdpr: boolean;
		instruments: { id: number; name: string }[];
	}) => {
		const userId = authUser.value?.id || (authUser.value as any)?.sub;
		if (!userId) return false;

		// 1. Update profiles table
		const { error: profileError } = await (supabase as any)
			.from("profiles")
			.update({
				first_name: payload.first_name,
				last_name: payload.last_name,
				disponibility: payload.disponibility,
				marketing: payload.marketing,
				gdpr: payload.gdpr,
				onboarded: true,
			})
			.eq("id", userId);

		if (profileError) {
			console.error("Error updating profile:", profileError);
			return false;
		}

		// 2. Clear existing instruments to avoid duplicates, then insert new ones
		await (supabase as any).from("user_instruments").delete().eq("user_id", userId);

		if (payload.instruments.length > 0) {
			const instrumentRows = payload.instruments.map((inst) => ({
				user_id: userId,
				instrument_id: inst.id,
			}));

			const { error: instrumentsError } = await (supabase as any)
				.from("user_instruments")
				.insert(instrumentRows);

			if (instrumentsError) {
				console.error("Error inserting instruments:", instrumentsError);
				return false;
			}
		}

		// 3. Re-fetch user to update the local state correctly
		await fetchUser();
		return true;
	};

	// Automatically sync the profile whenever the Supabase auth state changes
	watch(
		authUser,
		(newUser) => {
			if (newUser) {
				fetchUser();
			} else {
				user.value = null;
			}
		},
		{ immediate: true }, // immediate: true ensures it runs on initial app load if a user is already logged in
	);

	return {
		user,
		authUser,
		fetchUser,
		updateUserOnboarding,
	};
});
