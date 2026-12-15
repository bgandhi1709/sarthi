import fs from 'node:fs';
import path from 'node:path';

const src = path.resolve(process.cwd(), 'src');

const COMPONENT = /\.(tsx|vue)$/;
const NOT_A_COMPONENT = /\.(test|spec|stories)\.(tsx|ts|vue)$/;

const withoutStory: Record<string, string> = {};

const filesUnder = (dir: string): string[] =>
  fs
    .readdirSync(dir, { withFileTypes: true })
    .flatMap((entry) =>
      entry.isDirectory() ? filesUnder(path.join(dir, entry.name)) : [path.join(dir, entry.name)],
    );

const hasStory = (file: string) => {
  const base = path.join(src, file.replace(COMPONENT, ''));
  return ['.stories.tsx', '.stories.ts'].some((suffix) => fs.existsSync(base + suffix));
};

describe('the stories', () => {
  it('give every component a story, or a reason it has none', () => {
    const missing = filesUnder(src)
      .filter((file) => COMPONENT.test(file) && !NOT_A_COMPONENT.test(file))
      .map((file) => path.relative(src, file))
      .filter((file) => !file.startsWith('test/'))
      .filter((file) => !withoutStory[file] && !hasStory(file));

    expect(missing).toEqual([]);
  });

  it('do not list a component that now has a story, or no longer exists', () => {
    const stale = Object.keys(withoutStory).filter(
      (file) => !fs.existsSync(path.join(src, file)) || hasStory(file),
    );

    expect(stale).toEqual([]);
  });
});
