<script lang="ts" setup>
	import * as z from "zod";
	import type { FormSubmitEvent } from "@nuxt/ui";

	const supabase = useSupabaseClient();
	const toast = useToast();

	definePageMeta({
		layout: "auth",
	});

	const schema = z
		.object({
			password: z
				.string({ message: "Password is required" })
				.min(8, "Must be at least 8 characters"),
			confirmPassword: z.string({
				message: "Please confirm your password",
			}),
		})
		.refine((data) => data.password === data.confirmPassword, {
			message: "Passwords do not match",
			path: ["confirmPassword"],
		});

	const isSubmitting = ref(false);

	async function onSubmit(
		payload: FormSubmitEvent<{ password: string; confirmPassword: string }>,
	) {
		isSubmitting.value = true;

		const { error } = await supabase.auth.updateUser({
			password: payload.data.password,
		});

		isSubmitting.value = false;

		if (error) {
			toast.add({
				title: "Reset Failed",
				description: error.message,
				color: "error",
				icon: "i-lucide-alert-circle",
			});
		} else {
			toast.add({
				title: "Password Updated",
				description:
					"Your password has been successfully reset. You are now logged in.",
				color: "success",
				icon: "i-lucide-check-circle",
			});
			navigateTo("/");
		}
	}

	useSeoMeta({
		title: "Reset Password | Practevo",
		description: "Choose a new password for your Practevo account.",
		robots: "noindex, nofollow",
		ogTitle: "Reset Password | Practevo",
		ogDescription: "Choose a new password for your Practevo account.",
		ogType: "website",
		ogSiteName: "Practevo",
		twitterCard: "summary",
	});
</script>

<template>
	<UPageCard class="w-full max-w-md">
		<UAuthForm
			:schema="schema"
			:fields="[
				{
					name: 'password',
					type: 'password',
					label: 'New Password',
					placeholder: 'Enter your new password',
					required: true,
				},
				{
					name: 'confirmPassword',
					type: 'password',
					label: 'Confirm Password',
					placeholder: 'Confirm your new password',
					required: true,
				},
			]"
			title="Reset your password"
			description="Enter your new password below."
			:submit="{
				label: 'Reset Password',
				block: true,
				loading: isSubmitting,
			}"
			@submit="onSubmit"
		>
			<template #footer>
				<div
					class="flex flex-col items-center justify-center gap-3 text-sm text-text-grey mt-2"
				>
					<p>
						Remember your password?
						<NuxtLink
							to="/auth"
							class="text-primary font-medium cursor-pointer hover:underline transition-all"
						>
							Log in
						</NuxtLink>
					</p>
				</div>
			</template>
		</UAuthForm>
	</UPageCard>
</template>
