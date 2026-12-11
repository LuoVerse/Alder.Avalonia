# Alder.Avalonia pages

Read the target project's resolved Alder.Avalonia version from obj/project.assets.json after restore. With ProjectReference, read llms.txt in the referenced library checkout.

With PackageReference, first look for .alder-docs/<version>/llms.txt in this repository (an extracted Alder documentation ZIP). Otherwise open https://luoverse.github.io/Alder.Avalonia/versions/<version>/llms.txt with the resolved version. Resolve relative links against that index. For older versions without a snapshot, read the matching tag at https://github.com/LuoVerse/Alder.Avalonia/tags and its package XML documentation.

Choose the layout and controls using the scenario guide. Follow the same version's component reference, enum values, Gallery AXAML, ViewModel and sample data. Use the Appearance and motion section to check Light and Dark resources, visual states, and reduced motion. Render previews with the actual Alder controls and `AlderTheme`. Build against this project's dependency and exercise the requested interactions.

For workflow pages, follow the workflow editor's binding and JSON guide. Keep stable node, output and directory IDs when reopening a saved draft. For AI conversation pages, follow the chat guide for send, stop, streaming, and history. The host supplies the workflow execution or model client.

For fixed-format forms and refreshable views, use the matching Gallery examples to verify formatted and unmasked values, the refresh deferral lifetime, and which control owns scrolling. If the package is still being indexed, restore using the `.nupkg` from the matching GitHub Release as a local source.
