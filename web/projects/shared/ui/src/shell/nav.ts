import { IconName } from '../icon';

/**
 * One group of the menu. The words are in the texts under `nav.<key>`.
 * Written here until GET /api/me/start gives the menu of the person (stage 3): then a closed service and a page without
 * permission are not in it.
 */
export interface NavGroup {
  key: string;
  icon: IconName;
  /** The pages of the group. Only the open group shows them. */
  items?: readonly string[];
  /** In the bottom bar of a phone. Four groups, and «المزيد» is the fifth. */
  inBar?: boolean;
}
