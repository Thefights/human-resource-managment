const setActiveSidebarMenu = (clickedLink) => {
    const parentMenu = clickedLink.closest('.sidebar-menu-container')
    parentMenu?.classList.toggle('active', !clickedLink.classList.contains('collapsed'))
}

const collapseSidebar = () => {
    const HIDE_ELEMENT = 'hide'
    const elements = [
        document.querySelector('.sidebar'),
        document.querySelector('.sidebar-header'),
        ...document.querySelectorAll('.sidebar-item'),
        ...document.querySelectorAll('.sidebar-menu'),
    ]

    const shouldHide = !elements?.[0]?.classList.contains(HIDE_ELEMENT) || false
    elements.forEach((el) => el.classList.toggle(HIDE_ELEMENT, shouldHide))
}

const setActiveSidebarItemOnLoad = (route) => {
    const sidebarItems = [...document.querySelectorAll(".sidebar-item"), ...document.querySelectorAll(".sidebar-menu-item")]

    sidebarItems.forEach(item => {
        var hrefValue = item.getAttribute("href")
        if (!hrefValue) return;

        if (route.includes(hrefValue)) {
            item.classList.add("active")

            if (item.classList.contains("sidebar-menu-item")) {
                setActiveSidebarMenu(item)
                var sidebarItem = item.closest('.sidebar-item')
                var sidebarMenu = item.closest('.sidebar-menu')
                sidebarItem?.classList.toggle("collapsed", false)
                sidebarMenu?.classList.toggle("show", true)
            }
        }
    })
}