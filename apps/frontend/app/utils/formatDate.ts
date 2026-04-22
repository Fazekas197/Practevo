export const formatDate = (date: Date | string): string => {
	// Convert string to Date object if necessary
	const d = new Date(date);

	return new Intl.DateTimeFormat("ro-RO", {
		day: "2-digit",
		month: "2-digit",
		year: "numeric",
	}).format(d);
};
