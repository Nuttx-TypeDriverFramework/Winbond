cmake_minimum_required(VERSION 3.20)
file(READ "${CMAKE_CURRENT_LIST_DIR}/module.json" _module_json)
string(JSON _module_version GET "${_module_json}" version)
project(WinbondW25qxx VERSION ${_module_version} LANGUAGES NONE)

include(GNUInstallDirs)
include(CMakePackageConfigHelpers)
find_package(NuttxSDK 1 CONFIG REQUIRED)
nuttx_sdk_generate_package_registration(
  "${CMAKE_CURRENT_LIST_DIR}/module.json"
  "${CMAKE_CURRENT_BINARY_DIR}/WinbondW25qxxRegister.cmake")

set(_module_dir "${CMAKE_INSTALL_DATADIR}/nuttx/modules/w25qxx")
set(_config_dir "${CMAKE_INSTALL_LIBDIR}/cmake/WinbondW25qxx")
install(DIRECTORY native host DESTINATION "${_module_dir}"
        PATTERN "bin" EXCLUDE PATTERN "obj" EXCLUDE)
install(FILES "${CMAKE_CURRENT_SOURCE_DIR}/module.json"
              "${CMAKE_CURRENT_SOURCE_DIR}/CSConfig.cs"
        DESTINATION "${_module_dir}")
install(FILES "${CMAKE_CURRENT_BINARY_DIR}/WinbondW25qxxRegister.cmake"
        DESTINATION "${_config_dir}")
configure_package_config_file(
  "${CMAKE_CURRENT_SOURCE_DIR}/cmake/WinbondW25qxxConfig.cmake.in"
  "${CMAKE_CURRENT_BINARY_DIR}/install/WinbondW25qxxConfig.cmake"
  INSTALL_DESTINATION "${_config_dir}")
write_basic_package_version_file(
  "${CMAKE_CURRENT_BINARY_DIR}/WinbondW25qxxConfigVersion.cmake"
  VERSION "${PROJECT_VERSION}" COMPATIBILITY SameMajorVersion)
install(FILES "${CMAKE_CURRENT_BINARY_DIR}/install/WinbondW25qxxConfig.cmake"
              "${CMAKE_CURRENT_BINARY_DIR}/WinbondW25qxxConfigVersion.cmake"
        DESTINATION "${_config_dir}")
configure_file("${CMAKE_CURRENT_SOURCE_DIR}/cmake/WinbondW25qxxBuildConfig.cmake.in"
               "${CMAKE_CURRENT_BINARY_DIR}/WinbondW25qxxConfig.cmake" @ONLY)
