/**
 * Shared composable for authenticated API calls.
 * Reuse across all features (exercises, plans, journals).
 *
 * SSR-safe: useSupabaseClient() reads the token from cookies server-side.
 *
 * Usage:
 *   const { apiFetch } = useApiFetch();
 *   const data = await apiFetch<Exercise[]>('/exercise');
 *   await apiFetch('/exercise', { method: 'POST', body: payload });
 */
export const useApiFetch = () => {
	const config = useRuntimeConfig();
	const supabase = useSupabaseClient();

	const apiFetch = async <T>(
		endpoint: string,
		options: Parameters<typeof $fetch>[1] = {},
	): Promise<T> => {
		const { data } = await supabase.auth.getSession();
		const token = data?.session?.access_token;
		if (!token) throw new Error("Not authenticated");

		return await $fetch<T>(`${config.public.apiBase}${endpoint}`, {
			...options,
			headers: {
				...options.headers,
				Authorization: `Bearer ${token}`,
			},
		});
	};

	return { apiFetch };
};
