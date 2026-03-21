CONFIGURATION = Release
OUTPUTS := bin obj Output HatchTileCollisionEditor

all: build output

clean:
	@$(foreach out, $(OUTPUTS), rm -rf Build/$(out))

remake: clean all

build:
	@cd Source ; \
	msbuild /nologo /verbosity:minimal -p:Configuration=$(CONFIGURATION) HatchTileCollisionEditor.csproj; \
	cd ..

output:
	@rm -rf Build/Output/
	@mkdir Build/Output/
	@yes | cp Source/bin/$(CONFIGURATION)/* Build/Output/
	@rm -rf Build/bin/$(CONFIGURATION)/*

run:
	@cd Build && ./HatchTileCollisionEditor
