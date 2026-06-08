<script lang="ts" setup>
	import { z } from "zod";
	import type { FormSubmitEvent } from "@nuxt/ui";

	const toast = useToast();
	const metadataStore = useMetadataStore();
	const userStore = useUserStore();

	definePageMeta({
		layout: "auth",
	});

	const state = reactive({
		firstName: "",
		lastName: "",
		practiceHours: 1,
		instruments: [],
		newsletter: true,
		terms: true,
	});

	const schema = z.object({
		firstName: z.string().min(1, "First name is required"),
		lastName: z.string().min(1, "Last name is required"),
		practiceHours: z.number().min(1, "Practice hours cannot be negative"),
		instruments: z.array(z.any()).min(1, "Select at least one instrument"),
		newsletter: z.boolean(),
		terms: z.boolean().refine((val) => val === true, {
			message: "You must agree to the Terms and Conditions",
		}),
	});

	type Schema = z.output<typeof schema>;

	async function onSubmit(event: FormSubmitEvent<Schema>) {
		const success = await userStore.updateUserOnboarding({
			first_name: event.data.firstName,
			last_name: event.data.lastName,
			disponibility: event.data.practiceHours,
			marketing: event.data.newsletter,
			gdpr: event.data.terms,
			instruments: event.data.instruments,
		});

		if (success) {
			toast.add({
				title: "Onboarding Successful",
				description: `Welcome, ${event.data.firstName}!`,
			});
			// Navigate to the dashboard. The middleware will also allow this now that onboarded is true.
			navigateTo("/welcome");
		} else {
			toast.add({
				title: "Onboarding Failed",
				description:
					"There was an error saving your profile. Please try again.",
				color: "error",
			});
		}
	}

	useSeoMeta({
		title: "Complete Your Profile | Practevo",
		description:
			"Tell us about your musical background to personalize your Practevo experience.",
		robots: "noindex, nofollow",
		ogTitle: "Complete Your Profile | Practevo",
		ogDescription:
			"Tell us about your musical background to personalize your Practevo experience.",
		ogType: "website",
		ogSiteName: "Practevo",
		twitterCard: "summary",
	});
</script>

<template>
	<div class="flex flex-col items-center justify-center gap-4 p-4 w-full">
		<UPageCard class="w-full max-w-lg">
			<div class="mb-6 text-center">
				<h1 class="text-2xl font-bold">Complete your profile</h1>
				<p class="text-gray-500 mt-1">Tell us a bit about yourself.</p>
			</div>

			<UForm
				:state="state"
				:schema="schema"
				@submit="onSubmit"
				class="space-y-6"
			>
				<div class="flex flex-col md:flex-row gap-6">
					<UFormField
						name="firstName"
						label="First Name"
						class="flex-1"
					>
						<UInput
							v-model="state.firstName"
							placeholder="Enter your first name"
							class="w-full"
						/>
					</UFormField>

					<UFormField
						name="lastName"
						label="Last Name"
						class="flex-1"
					>
						<UInput
							v-model="state.lastName"
							placeholder="Enter your last name"
							class="w-full"
						/>
					</UFormField>
				</div>

				<UFormField name="practiceHours" label="Weekly Practice Hours">
					<UInputNumber
						v-model="state.practiceHours"
						:min="1"
						class="w-full"
						:ui="{ base: 'bg-bg-secondary!' }"
					/>
				</UFormField>

				<UFormField name="instruments" label="Instruments Played">
					<USelectMenu
						v-model="state.instruments"
						:items="metadataStore.instruments"
						label-key="name"
						multiple
						placeholder="Select instruments"
						class="w-full"
					/>
				</UFormField>

				<div class="space-y-2">
					<UFormField name="newsletter">
						<UCheckbox
							v-model="state.newsletter"
							label="I agree to receive newsletter and marketing emails"
						/>
					</UFormField>

					<UFormField name="terms">
						<UCheckbox v-model="state.terms">
							<template #label>
								I agree to the
								<NuxtLink
									to="/policy.pdf"
									target="_blank"
									class="text-primary font-medium hover:underline transition-all"
									@click.stop
								>
									Terms and Conditions
								</NuxtLink>
							</template>
						</UCheckbox>
					</UFormField>
				</div>

				<UButton type="submit" label="Complete Onboarding" block />
			</UForm>
		</UPageCard>
	</div>
</template>
