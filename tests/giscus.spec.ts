import { expect, test } from '@playwright/test';

const postUrl = '/2026/06/16/open-telemetry/';

test.describe('Giscus comments', () => {
  test('does not render on pages without a post layout', async ({ page }) => {
    for (const url of ['/', '/kategori/dotnet/', '/alla-inlagg/']) {
      await page.goto(url);
      await expect(page.locator('[data-giscus-comments]')).toHaveCount(0);
    }
  });

  test('uses the post canonical URL when configured', async ({ page }) => {
    await page.goto(postUrl);

    const comments = page.locator('[data-giscus-comments]');
    const embed = comments.locator('script[src="https://giscus.app/client.js"]');

    if (await comments.count() === 0) {
      test.skip(true, 'Giscus repository and category IDs are not configured.');
    }

    await expect(embed).toHaveAttribute('data-repo', 'pownas/blog.pownas.se');
    await expect(embed).toHaveAttribute('data-repo-id', 'MDEwOlJlcG9zaXRvcnkyOTIxMDM4Nzg=');
    await expect(embed).toHaveAttribute('data-category', 'General');
    await expect(embed).toHaveAttribute('data-category-id', 'DIC_kwDOEWkmxs4DOP3N');
    await expect(embed).toHaveAttribute('data-mapping', 'specific');
    await expect(embed).toHaveAttribute('data-term', `https://blog.pownas.se${postUrl}`);
    await expect(embed).toHaveAttribute('data-input-position', 'top');
    await expect(embed).toHaveAttribute('data-lang', 'en');
    await expect(embed).toHaveAttribute('data-loading', 'lazy');
  });
});
