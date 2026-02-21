.PHONY: build
build: dist/quietshield.zip

.PHONY: clean
clean:
	rm -rf dist

dist:
	mkdir -p dist

dist/QuietShield.dll: dist
	dotnet build

dist/quietshield.zip: dist/QuietShield.dll
	zip -Dj dist/quietshield.zip dist/QuietShield.dll Thunderstore/* README.md
