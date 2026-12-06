/** The names of a user which the display-name of that user is built from. */
export interface NamesOfUser {
  /** The user-name. */
  name?: string | null;
  /** The given name of the person the user belongs to. Only a user of an external login-provider has one. */
  givenName?: string | null;
  /** The family name of the person the user belongs to. Only a user of an external login-provider has one. */
  familyName?: string | null;
}

/**
 * Returns the name a user is shown with in the user-interface.
 * A user whose given name or family name is given is shown as "<given name> <family name> (<user-name>)", every other user is shown with its user-name.
 * A name is given when it contains at least one printable character.
 */
export function getUserDisplayName(user: NamesOfUser | null | undefined): string {
  const userName: string = user?.name ?? '';
  const nameOfPerson: string = [user?.givenName, user?.familyName]
    .map(name => (name ?? '').trim())
    .filter(name => name.length > 0)
    .join(' ');
  if (nameOfPerson.length === 0) {
    return userName;
  }
  return `${nameOfPerson} (${userName})`;
}
