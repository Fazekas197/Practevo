import { base64 } from "zod";

export default defineAppConfig({
	ui: {
		button: {
			slots: {},
			variants: {
				size: {
					md: {
						base: "py-3 lg:py-4 w-full justify-center font-bold text-sm lg:text-base cursor-pointer",
					},
				},
			},
			compoundVariants: [
				{
					size: "md",
					variant: "link",
					class: "font-normal pl-0 rounded-none text-text-grey active:text-text-grey/30 hover:text-text-grey/50 text-xs justify-start lg:text-sm border-t-2 border-bg-tertiary/50",
				},
				{
					size: "md",
					variant: "soft",
					class: "text-text-grey bg-bg-tertiary hover:bg-bg-tertiary/80",
				},
				{
					size: "md",
					variant: "ghost",
					class: "w-fit hover:text-white hover:bg-bg-tertiary",
				},
			],
		},
		checkbox: {
			variants: {
				size: { md: { wrapper: "text-sm lg:text-base" } },
			},
		},
		formField: {
			slots: {
				label: "text-xs lg:text-sm font-bold uppercase tracking-widest text-text-grey",
			},
		},
		input: {
			slots: {
				base: "p-4! lg:px-5! lg:py-4! text-sm! lg:text-base! bg-bg-secondary! text-text! border-none ring-0!",
			},
		},
		textarea: {
			slots: {
				base: "p-4! lg:px-5! lg:py-4! text-sm! lg:text-base! bg-bg-secondary! text-text! border-none ring-0!",
			},
		},
		selectMenu: {
			slots: {
				base: "p-4! lg:px-5! lg:py-4! text-sm! lg:text-base! bg-bg-secondary! text-text! border-none ring-0!",
			},
		},
		inputDate: {
			slots: {
				base: "p-4! lg:px-5! lg:py-4! text-sm! lg:text-base! bg-bg-secondary! text-text! border-none ring-0!",
				segment: "focus:bg-bg-tertiary!",
			},
		},
		inputNumber: {
			slots: {
				base: "p-4! lg:px-5! lg:py-4! text-sm! lg:text-base! bg-bg-tertiary! text-text! border-none ring-0!",
			},
		},
		modal: {
			slots: {
				content: "bg-bg-secondary ring-0!",
				header: "border-bg-tertiary p-5 relative",
				title: "text-text font-bold text-xl lg:text-2xl",
				close: "absolute top-1/2 -translate-y-1/2 right-5 ",
			},
			variants: {
				overlay: {
					true: {
						overlay: "bg-black/50",
					},
				},
			},
		},
		toast: {
			slots: {
				title: "lg:text-base text-text",
				description: "lg:text-base text-text-grey",
				icon: "lg:size-6",
			},
		},
		authForm: {
			slots: {
				title: "text-text",
			},
		},
		skeleton: {
			base: "bg-bg-tertiary",
		},
		chatMessage: {
			slots: {
				container: "p-0!",
			},
		},
	},
});
