import { arrayToObjectMap } from "@projectsbuild/library/utils";

export const PROJECT_ID_LENGTH = 8;
export const PROJECT_NAME_MIN_LENGTH = 2;
export const PROJECT_NAME_MAX_LENGTH = 125;
export const PROJECT_STATUSES = ["planning", "building", "complete"] as const;
export const PROJECT_STATUS = arrayToObjectMap(PROJECT_STATUSES);
