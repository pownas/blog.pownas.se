/// <reference types="node" />
import { test, expect } from '@playwright/test';
import * as fs from 'fs';
import * as path from 'path';

type PostTagRef = {
  postFile: string;
  tag: string;
};

type TagDefinition = {
  name: string;
};

function readPostTagRefs(postsDir: string): PostTagRef[] {
  const refs: PostTagRef[] = [];
  const postFiles = fs.readdirSync(postsDir).filter((name: string) => name.endsWith('.md'));

  for (const postFile of postFiles) {
    const fullPath = path.join(postsDir, postFile);
    const content = fs.readFileSync(fullPath, 'utf8');
    const tagMatch = content.match(/^tags:\s*(\[[^\r\n]*\])\s*$/m);
    if (!tagMatch) {
      continue;
    }

    const tags = JSON.parse(tagMatch[1]) as string[];
    for (const tag of tags) {
      refs.push({ postFile, tag });
    }
  }

  return refs;
}

test.describe('Taggtäckning mellan bloggposter och Bevel-data', () => {
  test('inläggstaggar matchar definitioner och taggvägar svarar', async ({ request }, testInfo) => {
    test.skip(
      testInfo.project.name !== 'chromium-desktop-light',
      'Detta är en datavalidering och körs en gång för att undvika duplicerade körningar.'
    );

    const repoRoot = path.resolve(__dirname, '..');
    const postsDir = path.join(repoRoot, 'BlogPownas', 'Data', 'Posts');
    const tagsPath = path.join(repoRoot, 'BlogPownas', 'Data', 'Tags', 'tags.json');
    const tagDefinitions = JSON.parse(fs.readFileSync(tagsPath, 'utf8')) as TagDefinition[];
    const definedTags = new Set(tagDefinitions.map(({ name }) => name.toLowerCase()));
    const postTags = readPostTagRefs(postsDir);
    const referencedTags = new Set(postTags.map(({ tag }) => tag.toLowerCase()));

    const missingDefinitions = postTags.filter(({ tag }) => !definedTags.has(tag.toLowerCase()));
    const unusedDefinitions = tagDefinitions.filter(({ name }) => !referencedTags.has(name.toLowerCase()));

    expect(
      missingDefinitions.map(({ postFile, tag }) => `${postFile}: ${tag}`),
      'Alla taggar i bloggposterna ska ha en definition.'
    ).toEqual([]);
    expect(
      unusedDefinitions.map(({ name }) => name),
      'Alla taggdefinitioner ska användas av minst ett inlägg.'
    ).toEqual([]);

    for (const route of ['/tag/dotnet/', '/kategori/dotnet/']) {
      const response = await request.get(route);
      expect(response.status(), `${route} svarade med HTTP ${response.status()}.`).toBeLessThan(400);
      expect(await response.text()).toContain('class="tag-page"');
    }
  });
});
