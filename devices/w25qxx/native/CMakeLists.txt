if(CONFIG_TYPED_DRIVER_FRAMEWORK AND CONFIG_W25QXX)
  add_library(w25qxx_driver STATIC
    "${CMAKE_CURRENT_LIST_DIR}/w25qxx.c")
  target_include_directories(w25qxx_driver PUBLIC
    "${CMAKE_CURRENT_LIST_DIR}/include")
  target_link_libraries(w25qxx_driver PRIVATE NuttxBuild::Config)
  target_compile_options(w25qxx_driver PRIVATE
    -ffunction-sections -fdata-sections -Wall -Wextra -Werror)
  add_library(WinbondW25qxx::Native ALIAS w25qxx_driver)
endif()
