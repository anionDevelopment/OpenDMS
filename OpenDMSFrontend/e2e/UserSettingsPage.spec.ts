import { Page, test } from '@playwright/test';
import { expectPageToLookLikeBaseline } from './support/VisualRegression';
import { simulateLoggedInUser } from './support/AuthenticatedSession';
import { simulateTags } from './support/SimulatedTags';
import { respondWith } from './support/SimulatedBackend';

/* The settings-page offers the containers of the user as default-container for new documents. The simulated user has none. */
async function simulateStorageLocations(page: Page): Promise<void> {
    await respondWith(page, '**/API/v4/OpenDMSBackend/GetAllViewableStorageLocations*', []);
}

test.describe('User-settings-page', () => {
    /*
     * The page is checked in both color-schemes, because the dark one is not a variation of a few colors of the
     * light one: every color-token of the theme has its own value there. A regression which only shows up in the
     * dark scheme - an element which keeps a bright background and becomes unreadable, for example - would stay
     * unnoticed if only one of the two was checked.
     */
    test('looks like the baseline-screenshot in the light color-scheme', async ({ page }) => {
        await simulateLoggedInUser(page, 'light');
        await simulateTags(page);
        await simulateStorageLocations(page);
        await expectPageToLookLikeBaseline(page, '/user/settings', 'light-user-settings-page');
    });

    test('looks like the baseline-screenshot in the dark color-scheme', async ({ page }) => {
        await simulateLoggedInUser(page, 'dark');
        await simulateTags(page);
        await simulateStorageLocations(page);
        await expectPageToLookLikeBaseline(page, '/user/settings', 'dark-user-settings-page');
    });
});
