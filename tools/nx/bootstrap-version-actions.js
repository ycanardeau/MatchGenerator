// Nx release version actions for Aigamo.MatchGenerator. The version lives in the root package.json and is
// bumped as for any JS project; on top of that, the release points BootstrapVersion in the generator's project
// file at the version it replaces. That version is already on nuget.org, whereas the new one only gets there
// once the release tag's workflow publishes it, so the release commit could not restore it.

const JsVersionActions = require('@nx/js/src/release/version-actions').default;

const csprojPath = 'Aigamo.MatchGenerator/Aigamo.MatchGenerator.csproj';

const bootstrapVersionPattern = /<BootstrapVersion>[^<]*<\/BootstrapVersion>/;

function writeBootstrapVersion(tree, version) {
	const contents = tree.read(csprojPath, 'utf-8');
	if (!bootstrapVersionPattern.test(contents)) {
		throw new Error(`Could not find a <BootstrapVersion> element in ${csprojPath}`);
	}
	tree.write(
		csprojPath,
		contents.replace(bootstrapVersionPattern, `<BootstrapVersion>${version}</BootstrapVersion>`),
	);
}

class BootstrapVersionActions extends JsVersionActions {
	async updateProjectVersion(tree, newVersion) {
		// Read before the base class writes newVersion over it.
		const { currentVersion } = await this.readCurrentVersionFromSourceManifest(tree);
		const logs = await super.updateProjectVersion(tree, newVersion);
		writeBootstrapVersion(tree, currentVersion);
		return [...logs, `✍️  BootstrapVersion ${currentVersion} written to ${csprojPath}`];
	}
}

module.exports = BootstrapVersionActions;
