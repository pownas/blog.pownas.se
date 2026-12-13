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
