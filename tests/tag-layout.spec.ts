import { expect, test } from '@playwright/test';

test.describe('Tag page layout', () => {
  test('tagged posts remain in a readable single column on desktop', async ({ page }) => {
    test.skip((page.viewportSize()?.width ?? 0) <= 700, 'Only relevant for non-mobile viewports.');

    await page.goto('/tag/dotnet/');

    const postItems = page.locator('.tag-page > .post-list .post-item');
    await expect(postItems.first()).toBeVisible();
    const leftEdges = await postItems.evaluateAll(items =>
      items.slice(0, 2).map(item => item.getBoundingClientRect().left)
    );

    expect(leftEdges.length).toBe(2);
    expect(Math.abs(leftEdges[0] - leftEdges[1])).toBeLessThanOrEqual(1);
    await expect(page.locator('.tag-page .home-link')).toBeVisible();
  });

  test('tag page posts fit the viewport on mobile', async ({ page }) => {
    test.skip((page.viewportSize()?.width ?? 0) > 700, 'Only relevant for narrow viewports.');

    await page.goto('/tag/dotnet/');

    const horizontalOverflow = await page.evaluate(() => {
      const { documentElement, body } = document;
      return Math.max(documentElement.scrollWidth, body.scrollWidth) - documentElement.clientWidth;
    });
    expect(horizontalOverflow).toBeLessThanOrEqual(1);

    const postLink = page.locator('.tag-page .post-item h3 a').first();
    await expect(postLink).toBeVisible();
    const linkBounds = await postLink.boundingBox();
    expect(linkBounds).not.toBeNull();
    expect(linkBounds?.x ?? 0).toBeGreaterThanOrEqual(0);
    expect((linkBounds?.x ?? 0) + (linkBounds?.width ?? 0)).toBeLessThanOrEqual(
      (page.viewportSize()?.width ?? 0) + 1
    );
  });
});
