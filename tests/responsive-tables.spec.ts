import { expect, test } from '@playwright/test';

test('Markdown and HTML tables scroll horizontally without overflowing the page', async ({ page }) => {
  await page.goto('/2026/07/19/bemastra-net10-options-pattern/');

  const markdownTable = page.locator('.post-content table').first();
  await expect(markdownTable).toBeVisible();
  await expect(markdownTable).toHaveCSS('display', 'block');
  await expect(markdownTable).toHaveCSS('overflow-x', 'auto');

  await page.locator('.post-content').evaluate(postContent => {
    const table = document.createElement('table');
    const row = table.insertRow();

    table.dataset.responsiveTableTest = 'true';
    for (let index = 0; index < 8; index += 1) {
      const cell = row.insertCell();
      cell.textContent = `Wide table column ${index}`;
      cell.style.whiteSpace = 'nowrap';
    }

    postContent.appendChild(table);
  });

  const htmlTable = page.locator('[data-responsive-table-test]');
  await expect(htmlTable).toHaveCSS('display', 'block');
  await expect(htmlTable).toHaveCSS('overflow-x', 'auto');

  const dimensions = await htmlTable.evaluate(table => ({
    clientWidth: table.clientWidth,
    scrollWidth: table.scrollWidth,
    contentWidth: table.parentElement?.clientWidth ?? 0,
    documentWidth: document.documentElement.scrollWidth,
    viewportWidth: document.documentElement.clientWidth,
  }));

  expect(dimensions.scrollWidth).toBeGreaterThan(dimensions.clientWidth);
  expect(dimensions.clientWidth).toBeLessThanOrEqual(dimensions.contentWidth);
  expect(dimensions.documentWidth).toBeLessThanOrEqual(dimensions.viewportWidth + 1);
});

test('incidence matrix has vertical headings and a clear homepage link at every viewport size', async ({ page }) => {
  await page.goto('/2026/11/28/avancerad-mjukvaruarkitektur-residuality/');

  const matrix = page.locator('.post-content table.incidence-matrix');
  const componentHeadings = matrix.locator('thead th:not(:first-child)');
  const homepageNavLink = page.locator('#site-navigation > a.page-link[href="/"]');
  await expect(matrix).toBeVisible();
  await expect(componentHeadings).toHaveCount(7);
  await expect(componentHeadings.first()).toHaveCSS('writing-mode', 'vertical-rl');
  await expect(homepageNavLink).toHaveAttribute('href', '/');
  await expect(page.getByRole('link', { name: 'Till bloggens startsida' })).toHaveAttribute('href', '/');

  await page.setViewportSize({ width: 375, height: 812 });
  await page.locator('.nav-toggle').click();
  await expect(homepageNavLink).toBeVisible();
  await expect(homepageNavLink).toHaveAccessibleName('Bloggens startsida');
  await expect(componentHeadings.first()).toHaveCSS('writing-mode', 'vertical-rl');
  await expect(matrix).toHaveCSS('overflow-x', 'auto');

  const dimensions = await matrix.evaluate(table => ({
    clientWidth: table.clientWidth,
    scrollWidth: table.scrollWidth,
    documentWidth: document.documentElement.scrollWidth,
    viewportWidth: document.documentElement.clientWidth,
  }));
  expect(dimensions.scrollWidth).toBeGreaterThan(dimensions.clientWidth);
  expect(dimensions.documentWidth).toBeLessThanOrEqual(dimensions.viewportWidth + 1);
});
