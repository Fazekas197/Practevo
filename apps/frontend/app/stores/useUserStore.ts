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
	};
});
